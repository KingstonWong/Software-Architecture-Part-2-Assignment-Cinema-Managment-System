using System.ComponentModel.DataAnnotations;

namespace Cinema_Assignment.Model
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public string OrderGroupId { get; set; } // OrderGroupId to group multiple seats together, same Guid for same movie booking
        public string OrderStatus { get; set; }
        public string UserId { get; set; }

        public int MovieId { get; set; }
        public string MovieName { get; set; }
        public string MovieImagePath { get; set; }

        public int MovieScheduleId { get; set; }
        public string MovieScheduleCompanyId { get; set; }

        public DateTime MovieStartTime { get; set; }
        public DateTime MovieEndTime { get; set; }

        public int RoomId { get; set; }
        public string RoomTypeOption { get; set; }

        public string SeatId { get; set; }
        public string SeatName { get; set; }
        public string SeatStatus { get; set; }
        public double SeatPrice { get; set; }
        public DateTime BookingTime { get; set; }
        public DateTime lastUpdateTime { get; set; }
    }

    public class OrderRequest
    {
        public string MovieScheduleCompanyId { get; set; }
        public int MovieId { get; set; }
        public string MovieName { get; set; }
        public string MovieImagePath { get; set; }
        public DateTime MovieStartTime { get; set; }
        public DateTime MovieEndTime { get; set; }
        public int RoomId { get; set; }
        public string RoomTypeOption { get; set; }
        public List<SeatParam> Seats { get; set; }
    }

    public class SeatParam
    {
        public string SeatId { get; set; }
        public string SeatName { get; set; }
        public double SeatPrice { get; set; }
    }
}
