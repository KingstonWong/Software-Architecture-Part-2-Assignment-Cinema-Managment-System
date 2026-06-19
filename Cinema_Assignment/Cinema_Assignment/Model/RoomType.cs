using System.ComponentModel.DataAnnotations;

namespace Cinema_Assignment.Model
{
    public class RoomType
    {
        [Key]
        public int RoomId { get; set; }
        public string RoomTypeOption { get; set; }
        public int MaxSeat { get; set; }
        public int XSeat { get; set; }
        public int YSeat { get; set; }
        public double SeatPrice { get; set; }
    }
}
