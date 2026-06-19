namespace Cinema_Assignment.Model
{
    public class ScheduleSeatRecord
    {
        public int Id { get; set; }
        public string SeatId { get; set; }
        public string SeatName { get; set; } // A1 A2
        public string SeatStatus { get; set; } // Empty, Booked, Pending 
        public double SeatPrice { get; set; }

        public DateTime? ExpireTime { get; set; } // when pending expires

        public string? UserId { get; set; }
        public string OrderId { get; set; }

        public int RoomId { get; set; }

        public int MovieScheduleId { get; set; }
        public string MovieScheduleCompanyId { get; set; }

        public DateTime BookingTime { get; set; }
        public DateTime lastUpdateTime { get; set; }
    }
}
