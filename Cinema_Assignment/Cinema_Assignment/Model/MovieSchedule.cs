using System.ComponentModel.DataAnnotations;

namespace Cinema_Assignment.Model
{
    public class MovieSchedule
    {
        [Key]
        public int MovieScheduleId { get; set; }
        public string MovieScheduleCompanyId { get; set; }
        public DateTime MovieStartTime { get; set; }
        public DateTime MovieEndTime { get; set; }
        public int MovieId { get; set; }
        public int RoomId { get; set; }
    }

    public class SearchSeatRecordParam
    {
        public string MovieScheduleCompanyId { get; set; }
    }
}
