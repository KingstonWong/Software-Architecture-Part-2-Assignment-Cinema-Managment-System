using Cinema_Assignment.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Cinema_Assignment.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Authorize(Roles = "admin")]
    public class AdminFunctionController : Controller
    {
        public IConfiguration configuration { get; set; }

        public AppDbContext db;

        public AdminFunctionController(IConfiguration _configuration, AppDbContext _db)
        {
            this.configuration = _configuration;
            this.db = _db;
        }

        // Movie CRUD
        [HttpGet]
        public IActionResult GetAllMovies()
        {
            var movies = db.MovieTable.ToList();
            return Ok(movies);
        }

        [HttpGet("{id}")]
        public IActionResult GetMovieById(int id)
        {
            var movie = db.MovieTable.FirstOrDefault(m => m.MovieId == id);
            if (movie == null)
                return NotFound(new { message = "Movie not found." });

            return Ok(movie);
        }

        [HttpPost]
        public IActionResult AddMovie([FromBody] Movie movie)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            db.MovieTable.Add(movie);
            db.SaveChanges();
            return Ok(new { message = "Movie added successfully." });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMovie(int id, [FromBody] Movie updatedMovie)
        {
            var movie = db.MovieTable.FirstOrDefault(m => m.MovieId == id);
            if (movie == null)
                return NotFound(new { message = "Movie not found." });

            movie.MovieName = updatedMovie.MovieName;
            movie.Description = updatedMovie.Description;
            movie.MovieImagePath = updatedMovie.MovieImagePath;
            movie.ReleaseDate = updatedMovie.ReleaseDate;
            movie.MovieTrailerLink = updatedMovie.MovieTrailerLink;
            movie.IsPopular = updatedMovie.IsPopular;
            movie.IsNowShowing = updatedMovie.IsNowShowing;
            movie.IsComingSoon = updatedMovie.IsComingSoon;

            db.SaveChanges();
            return Ok(new { message = "Movie updated successfully." });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMovie(int id)
        {
            var movie = db.MovieTable.FirstOrDefault(m => m.MovieId == id);
            if (movie == null)
                return NotFound(new { message = "Movie not found." });

            db.MovieTable.Remove(movie);
            db.SaveChanges();
            return Ok(new { message = "Movie deleted successfully." });
        }

        // MovieSchedule CRUD
        [HttpGet]
        public IActionResult GetAllMovieSchedules()
        {
            var schedules = db.MovieScheduleTable.ToList();
            return Ok(schedules);
        }

        [HttpGet("{id}")]
        public IActionResult GetMovieScheduleById(int id)
        {
            var search = db.MovieScheduleTable.FirstOrDefault(s => s.MovieScheduleId == id);
            if (search == null)
                return NotFound(new { message = "Schedule not found." });

            var searchroomtype = db.RoomTypeTable.FirstOrDefault(s => s.RoomId == search.RoomId);
            return Ok(new
            {
                MovieSchedule = search,
                RoomType = searchroomtype
            });
        }

        [HttpPost]
        public IActionResult AddMovieSchedule([FromBody] MovieSchedule movieSchedule)
        {
            var checkRoomType = db.RoomTypeTable.FirstOrDefault(r => r.RoomId == movieSchedule.RoomId);
            var checkMovie = db.MovieTable.FirstOrDefault(m => m.MovieId == movieSchedule.MovieId);

            if (checkRoomType == null)
            {
                return Ok("RoomType Id Invalid");
            }
            else if (checkMovie == null)
            {
                return Ok("Movie Id Invalid");
            }

            MovieSchedule CreateNewMovieData = new MovieSchedule
            {
                MovieStartTime = movieSchedule.MovieStartTime,
                MovieScheduleCompanyId = Guid.NewGuid().ToString(),
                MovieEndTime = movieSchedule.MovieEndTime,
                MovieId = movieSchedule.MovieId,
                RoomId = movieSchedule.RoomId,
            };

            string[] alphabet = Enumerable.Range('A', 26)
                                .Select(x => ((char)x).ToString())
                                .ToArray();

            for (int i = 0; i < checkRoomType.YSeat; i++)
            {
                for (int z = 0; z < checkRoomType.XSeat; z++)
                {
                    db.ScheduleSeatRecordTable.Add(new ScheduleSeatRecord
                    {
                        BookingTime = DateTime.MinValue,
                        lastUpdateTime = DateTime.MinValue,
                        RoomId = movieSchedule.RoomId,
                        SeatId = "Seat-" + Guid.NewGuid(),
                        SeatName = alphabet[i] + "-" + z,
                        SeatPrice = checkRoomType.SeatPrice,
                        SeatStatus = "Empty",
                        UserId = "",
                        OrderId = "",
                        MovieScheduleId = 0,
                        MovieScheduleCompanyId = CreateNewMovieData.MovieScheduleCompanyId
                    });
                }
            }

            db.MovieScheduleTable.Add(CreateNewMovieData);
            db.SaveChanges();
            return Ok(new
            {
                movieSchedule,
                message = "Movie Schedule Create Successful"
            });
        }

        // Check Seat Record...
        [HttpGet]
        public IActionResult CheckSeatRecord()
        {
            return Ok(db.ScheduleSeatRecordTable);
        }

        [HttpDelete]
        public IActionResult DeleteSeatRecord()
        {

            db.MovieScheduleTable.RemoveRange(db.MovieScheduleTable);
            db.ScheduleSeatRecordTable.RemoveRange(db.ScheduleSeatRecordTable);
            db.SaveChanges();
            return Ok("All Seat Record Delete Success");
        }

        [HttpPost]
        public IActionResult SearchSeatRecordByScheduleId([FromBody] SearchSeatRecordParam searchSeatRecordParam)
        {
            var search = db.ScheduleSeatRecordTable
                               .Where(s => s.MovieScheduleCompanyId == searchSeatRecordParam.MovieScheduleCompanyId)
                               .ToList();

            return Ok(search);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMovieSchedule(int id, [FromBody] MovieSchedule updatedSchedule)
        {
            var schedule = db.MovieScheduleTable.FirstOrDefault(s => s.MovieScheduleId == id);
            if (schedule == null)
                return NotFound(new { message = "Schedule not found." });

            // Check if room type changed
            bool roomChanged = schedule.RoomId != updatedSchedule.RoomId;

            // Update schedule fields
            schedule.MovieStartTime = updatedSchedule.MovieStartTime;
            schedule.MovieEndTime = updatedSchedule.MovieEndTime;
            schedule.MovieId = updatedSchedule.MovieId;
            schedule.RoomId = updatedSchedule.RoomId;

            // If room type changed, regenerate seat records
            if (roomChanged)
            {
                // Delete existing seats for this schedule
                var existingSeats = db.ScheduleSeatRecordTable
                    .Where(s => s.MovieScheduleCompanyId == schedule.MovieScheduleCompanyId)
                    .ToList();

                db.ScheduleSeatRecordTable.RemoveRange(existingSeats);
                db.SaveChanges();

                // Fetch new room details
                var newRoomType = db.RoomTypeTable.FirstOrDefault(r => r.RoomId == updatedSchedule.RoomId);
                if (newRoomType == null)
                    return BadRequest(new { message = "Invalid new room type." });

                // Generate new seat layout
                string[] alphabet = Enumerable.Range('A', 26)
                                    .Select(x => ((char)x).ToString())
                                    .ToArray();

                for (int i = 0; i < newRoomType.YSeat; i++)
                {
                    for (int z = 0; z < newRoomType.XSeat; z++)
                    {
                        db.ScheduleSeatRecordTable.Add(new ScheduleSeatRecord
                        {
                            BookingTime = DateTime.MinValue,
                            lastUpdateTime = DateTime.MinValue,
                            RoomId = newRoomType.RoomId,
                            SeatId = "Seat-" + Guid.NewGuid(),
                            SeatName = alphabet[i] + "-" + z,
                            SeatPrice = newRoomType.SeatPrice,
                            SeatStatus = "Empty",
                            UserId = "",
                            OrderId = "",
                            MovieScheduleId = id,
                            MovieScheduleCompanyId = schedule.MovieScheduleCompanyId
                        });
                    }
                }
            }

            db.SaveChanges();

            return Ok(new
            {
                message = "Schedule updated successfully.",
                seatRegenerated = roomChanged
            });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMovieSchedule(int id)
        {
            var schedule = db.MovieScheduleTable.FirstOrDefault(s => s.MovieScheduleId == id);
            if (schedule == null)
                return NotFound(new { message = "Schedule not found." });

            db.MovieScheduleTable.Remove(schedule);
            db.SaveChanges();
            return Ok(new { message = "Schedule deleted successfully." });
        }

        // RoomType CRUD
        [HttpGet]
        public IActionResult GetAllRoomTypes()
        {
            var rooms = db.RoomTypeTable.ToList();
            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public IActionResult GetRoomTypeById(int id)
        {
            var room = db.RoomTypeTable.FirstOrDefault(r => r.RoomId == id);
            if (room == null)
                return NotFound(new { message = "Room type not found." });

            return Ok(room);
        }

        [HttpPost]
        public IActionResult AddRoomType([FromBody] RoomType roomType)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            roomType.MaxSeat = roomType.XSeat * roomType.YSeat;

            db.RoomTypeTable.Add(roomType);
            db.SaveChanges();
            return Ok(new { message = "Room type added successfully." });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRoomType(int id, [FromBody] RoomType updatedRoomType)
        {
            var room = db.RoomTypeTable.FirstOrDefault(r => r.RoomId == id);
            if (room == null)
                return NotFound(new { message = "Room type not found." });

            room.RoomTypeOption = updatedRoomType.RoomTypeOption;
            room.MaxSeat = updatedRoomType.XSeat * updatedRoomType.YSeat;
            room.XSeat = updatedRoomType.XSeat;
            room.YSeat = updatedRoomType.YSeat;
            room.SeatPrice = updatedRoomType.SeatPrice;

            db.SaveChanges();
            return Ok(new { message = "Room type updated successfully." });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRoomType(int id)
        {
            var room = db.RoomTypeTable.FirstOrDefault(r => r.RoomId == id);
            if (room == null)
                return NotFound(new { message = "Room type not found." });

            db.RoomTypeTable.Remove(room);
            db.SaveChanges();
            return Ok(new { message = "Room type deleted successfully." });
        }

        [HttpGet]
        public IActionResult GetDashboardStatus()
        {
            var movieCount = db.MovieTable.Count();
            var scheduleCount = db.MovieScheduleTable.Count();
            var roomTypeCount = db.RoomTypeTable.Count();
            var userCount = db.UserTable.Count();

            return Ok(new
            {
                Movies = movieCount,
                Schedules = scheduleCount,
                RoomTypes = roomTypeCount,
                Users = userCount
            });
        }
    }
}
