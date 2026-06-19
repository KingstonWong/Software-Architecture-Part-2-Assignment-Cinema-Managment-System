using Cinema_Assignment.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Cinema_Assignment.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Authorize(Roles = "user")]

    public class UserFunctionController : Controller
    {
        public IConfiguration configuration { get; set; }

        public AppDbContext db;

        private readonly IHubContext<MovieHub> hubContext;

        public UserFunctionController(IConfiguration _configuration, AppDbContext _db, IHubContext<MovieHub> _hubContext)
        {
            this.configuration = _configuration;
            this.db = _db;
            hubContext = _hubContext;
        }

        [HttpGet]
        public IActionResult GetAllMovies()
        {
            var movies = db.MovieTable.ToList();
            return Ok(movies);
        }

        [HttpGet]
        public IActionResult GetMovieById(int movieId)
        {
            var movie = db.MovieTable.FirstOrDefault(m => m.MovieId == movieId);
            if (movie == null)
                return NotFound(new { message = "Movie not found." });

            return Ok(movie);
        }

        [HttpGet]
        public IActionResult GetAllRoomTypes()
        {
            var rooms = db.RoomTypeTable.ToList();
            return Ok(rooms);
        }

        [HttpGet]
        public IActionResult GetAllMovieSchedules()
        {
            var schedules = db.MovieScheduleTable.ToList();
            return Ok(schedules);
        }

        [HttpPost]
        public IActionResult GetMovieSchedulesByCompany([FromBody] SearchSeatRecordParam param)
        {
            if (string.IsNullOrEmpty(param.MovieScheduleCompanyId))
                return BadRequest(new { message = "MovieScheduleCompanyId is required." });

            var schedules = db.MovieScheduleTable
                .Where(ms => ms.MovieScheduleCompanyId == param.MovieScheduleCompanyId)
                .ToList();

            if (!schedules.Any())
                return NotFound(new { message = "No schedules found." });

            return Ok(schedules);
        }

        [HttpGet]
        public IActionResult GetMovieScheduleByCompanyId(string movieScheduleCompanyId)
        {
            var schedule = db.MovieScheduleTable.FirstOrDefault(x => x.MovieScheduleCompanyId == movieScheduleCompanyId);
            if (schedule == null)
                return NotFound(new { message = "Schedule not found" });

            var movie = db.MovieTable.FirstOrDefault(m => m.MovieId == schedule.MovieId);
            var room = db.RoomTypeTable.FirstOrDefault(r => r.RoomId == schedule.RoomId);

            var result = new
            {
                schedule.MovieScheduleId,
                schedule.MovieScheduleCompanyId,
                schedule.MovieStartTime,
                schedule.MovieEndTime,
                schedule.RoomId,
                RoomTypeOption = room?.RoomTypeOption ?? "",
                schedule.MovieId,
                MovieName = movie?.MovieName ?? "Unknown Movie",
                MovieImagePath = movie?.MovieImagePath ?? "",
            };

            return Ok(result);
        }


        [HttpPost]
        public IActionResult SearchSeatRecordByScheduleId([FromBody] SearchSeatRecordParam searchSeatRecordParam)
        {
            if (searchSeatRecordParam == null || string.IsNullOrEmpty(searchSeatRecordParam.MovieScheduleCompanyId))
                return BadRequest(new { message = "Missing schedule ID" });

            var now = DateTime.Now;

            // Auto release expired pending seats
            var expiredSeats = db.ScheduleSeatRecordTable
                .Where(s => s.SeatStatus == "Pending" && s.ExpireTime < now)
                .ToList();

            foreach (var seat in expiredSeats)
            {
                seat.SeatStatus = "Empty";
                seat.UserId = null;
                seat.ExpireTime = null;
                seat.lastUpdateTime = now;
            }
            db.SaveChanges();

            // Return current seat list
            var seatRecords = db.ScheduleSeatRecordTable
                .Where(x => x.MovieScheduleCompanyId == searchSeatRecordParam.MovieScheduleCompanyId)
                .Select(x => new
                {
                    seatId = x.SeatId,
                    seatName = x.SeatName,
                    seatPrice = x.SeatPrice,
                    isOccupied = x.SeatStatus != "Empty"
                })
                .ToList();

            if (!seatRecords.Any())
                return NotFound(new { message = "No seats found" });

            return Ok(seatRecords);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderRequest request)
        {
            var userId = HttpContext.User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            if (userId == null)
                return Unauthorized(new { message = "Invalid user." });

            if (request == null || request.Seats == null || request.Seats.Count == 0)
                return BadRequest(new { message = "Invalid request or no seats selected." });

            var now = DateTime.Now;
            var commonOrderId = Guid.NewGuid().ToString(); // Common ID for same booking

            using var transaction = db.Database.BeginTransaction();
            try
            {
                // Find the related scheduleId for tracking
                var schedule = db.MovieScheduleTable
                    .FirstOrDefault(x => x.MovieScheduleCompanyId == request.MovieScheduleCompanyId);
                var scheduleId = schedule?.MovieScheduleId ?? 0;

                foreach (var seat in request.Seats)
                {
                    var seatRecord = db.ScheduleSeatRecordTable.FirstOrDefault(s =>
                        s.SeatId == seat.SeatId &&
                        s.MovieScheduleCompanyId == request.MovieScheduleCompanyId);

                    if (seatRecord == null)
                        return NotFound(new { message = $"Seat {seat.SeatName} not found." });

                    if (seatRecord.SeatStatus == "Sold")
                        return BadRequest(new { message = $"Seat {seat.SeatName} is already sold." });

                    if (seatRecord.SeatStatus == "Pending" && seatRecord.ExpireTime > now)
                        return BadRequest(new { message = $"Seat {seat.SeatName} is temporarily locked by another user." });

                    // Lock seat for 5 minutes
                    seatRecord.SeatStatus = "Pending";
                    seatRecord.UserId = userId;
                    seatRecord.ExpireTime = now.AddMinutes(5);
                    seatRecord.lastUpdateTime = now;
                    seatRecord.OrderId = commonOrderId;

                    var order = new Order
                    {
                        OrderStatus = "Pending",
                        UserId = userId,
                        MovieId = request.MovieId,
                        MovieName = request.MovieName,
                        MovieImagePath = request.MovieImagePath,
                        MovieScheduleCompanyId = request.MovieScheduleCompanyId,
                        MovieScheduleId = scheduleId,
                        MovieStartTime = schedule.MovieStartTime,
                        MovieEndTime = schedule.MovieEndTime,
                        RoomId = request.RoomId,
                        RoomTypeOption = request.RoomTypeOption,
                        SeatId = seat.SeatId,
                        SeatName = seat.SeatName,
                        SeatPrice = seat.SeatPrice,
                        SeatStatus = "Booked",
                        BookingTime = now,
                        lastUpdateTime = now,
                        OrderGroupId = commonOrderId
                    };

                    db.OrderTable.Add(order);
                }

                db.SaveChanges();
                transaction.Commit();

                // Real-time seat update (Pending)
                await hubContext.Clients.Group(request.MovieScheduleCompanyId)
                    .SendAsync("ReceiveSeatUpdate", new
                    {
                        Type = "Pending",
                        MovieScheduleCompanyId = request.MovieScheduleCompanyId,
                        Seats = request.Seats.Select(s => new
                        {
                            s.SeatId,
                            s.SeatName,
                            Status = "Pending"
                        })
                    });

                return Ok(new
                {
                    message = "Order created successfully.",
                    orderGroupId = commonOrderId
                });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, new { message = "Error creating order.", error = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult GetPendingOrders()
        {
            var userId = HttpContext.User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            if (userId == null)
                return Unauthorized();

            var pendingOrders = db.OrderTable
                .Where(o => o.UserId == userId && o.OrderStatus == "Pending")
                .GroupBy(o => o.OrderGroupId)
                .Select(g => new
                {
                    OrderGroupId = g.Key,
                    MovieScheduleCompanyId = g.First().MovieScheduleCompanyId,
                    MovieName = g.First().MovieName,
                    MovieImagePath = g.First().MovieImagePath,
                    RoomTypeOption = g.First().RoomTypeOption,
                    OrderStatus = g.First().OrderStatus,
                    Seats = g.Select(x => x.SeatName).ToList(),
                    TotalPrice = g.Sum(x => x.SeatPrice),
                    OrderIds = g.Select(x => x.OrderId).ToList(),
                    ExpireTime = db.ScheduleSeatRecordTable
                        .Where(s => s.OrderId == g.Key)
                        .Select(s => s.ExpireTime)
                        .FirstOrDefault()
                })
                .ToList();

            return Ok(pendingOrders);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmPayment([FromBody] List<int> orderIds)
        {
            var userId = HttpContext.User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            if (userId == null)
                return Unauthorized(new { message = "Invalid user." });

            var orders = db.OrderTable
                .Where(o => orderIds.Contains(o.OrderId) && o.UserId == userId)
                .ToList();

            if (!orders.Any())
                return NotFound(new { message = "Orders not found." });

            foreach (var order in orders)
            {
                order.OrderStatus = "Paid";
                order.lastUpdateTime = DateTime.Now;

                var seatRecord = db.ScheduleSeatRecordTable
                    .FirstOrDefault(s => s.SeatId == order.SeatId &&
                                         s.MovieScheduleCompanyId == order.MovieScheduleCompanyId);

                if (seatRecord != null)
                {
                    seatRecord.SeatStatus = "Sold";
                    seatRecord.ExpireTime = null;
                    seatRecord.lastUpdateTime = DateTime.Now;
                }
            }

            // Real time seat update (sold)
            await hubContext.Clients.Group(orders.First().MovieScheduleCompanyId)
                .SendAsync("ReceiveSeatUpdate", new
                {
                    Type = "Sold",
                    MovieScheduleCompanyId = orders.First().MovieScheduleCompanyId,
                    Seats = orders.Select(o => new
                    {
                        o.SeatId,
                        o.SeatName,
                        Status = "Sold"
                    })
                });

            db.SaveChanges();
            return Ok(new { message = "Payment successful." });
        }

        [HttpPost]
        public async Task<IActionResult> CancelOrder([FromBody] List<int> orderIds)
        {
            if (orderIds == null || orderIds.Count == 0)
                return BadRequest(new { message = "No order IDs provided." });

            var userId = HttpContext.User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            if (userId == null)
                return Unauthorized(new { message = "Invalid user." });

            using var transaction = db.Database.BeginTransaction();
            try
            {
                // Get only the user’s pending orders
                var orders = db.OrderTable
                    .Where(o => orderIds.Contains(o.OrderId) && o.UserId == userId && o.OrderStatus == "Pending")
                    .ToList();

                if (!orders.Any())
                    return NotFound(new { message = "No pending orders found for cancellation." });

                foreach (var order in orders)
                {
                    // Cancel the order
                    order.OrderStatus = "Cancelled";
                    order.lastUpdateTime = DateTime.Now;

                    // Reset the seat to available
                    var seatRecord = db.ScheduleSeatRecordTable.FirstOrDefault(s =>
                        s.SeatId == order.SeatId &&
                        s.MovieScheduleCompanyId == order.MovieScheduleCompanyId);

                    if (seatRecord != null)
                    {
                        seatRecord.SeatStatus = "Empty";
                        seatRecord.UserId = null;
                        seatRecord.ExpireTime = null;
                        seatRecord.lastUpdateTime = DateTime.Now;
                    }
                }

                db.SaveChanges();
                transaction.Commit();

                // 🔔 Broadcast seat released update
                await hubContext.Clients.Group(orders.First().MovieScheduleCompanyId)
                    .SendAsync("ReceiveSeatUpdate", new
                    {
                        Type = "Released",
                        MovieScheduleCompanyId = orders.First().MovieScheduleCompanyId,
                        Seats = orders.Select(o => new
                        {
                            o.SeatId,
                            o.SeatName,
                            Status = "Empty"
                        })
                    });

                return Ok(new
                {
                    message = "Order cancelled successfully. Seats are now available for others."
                });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, new { message = "Error cancelling order.", error = ex.Message });
            }
        }

        [HttpDelete]
        public IActionResult DeleteExpired(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return BadRequest(new { message = "Missing order group ID" });

            var orders = db.OrderTable
                .Where(o => o.OrderGroupId == orderId && o.OrderStatus == "Pending")
                .ToList();

            if (!orders.Any())
                return NotFound(new { message = "No pending orders found for this group" });

            foreach (var order in orders)
            {
                // Release seat back to available
                var seatRecord = db.ScheduleSeatRecordTable.FirstOrDefault(s =>
                    s.SeatId == order.SeatId &&
                    s.MovieScheduleCompanyId == order.MovieScheduleCompanyId);

                if (seatRecord != null)
                {
                    seatRecord.SeatStatus = "Empty";
                    seatRecord.UserId = null;
                    seatRecord.ExpireTime = null;
                    seatRecord.lastUpdateTime = DateTime.Now;
                }

                // Remove the order
                db.OrderTable.Remove(order);
            }

            db.SaveChanges();

            return Ok(new { message = $"Expired order group {orderId} deleted and seats released." });
        }


        [HttpGet]
        public IActionResult GetOrderHistory()
        {
            var userId = HttpContext.User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            if (userId == null)
                return Unauthorized(new { message = "Invalid user." });

            // Fetch Paid + Cancelled orders only
            var orders = db.OrderTable
                .Where(o => o.UserId == userId && (o.OrderStatus == "Paid" || o.OrderStatus == "Cancelled"))
                .GroupBy(o => o.OrderGroupId)
                .Select(g => new
                {
                    OrderGroupId = g.Key,
                    MovieName = g.First().MovieName,
                    MovieImagePath = g.First().MovieImagePath,
                    RoomTypeOption = g.First().RoomTypeOption,
                    OrderStatus = g.First().OrderStatus,
                    MovieScheduleCompanyId = g.First().MovieScheduleCompanyId,
                    BookingTime = g.First().BookingTime,
                    MovieStartTime = g.First().MovieStartTime,
                    MovieEndTime = g.First().MovieEndTime,
                    Seats = g.Select(x => x.SeatName).ToList(),
                    TotalPrice = g.Sum(x => x.SeatPrice)
                })
                .OrderByDescending(x => x.BookingTime)
                .ToList();

            return Ok(orders);
        }


    }
}
