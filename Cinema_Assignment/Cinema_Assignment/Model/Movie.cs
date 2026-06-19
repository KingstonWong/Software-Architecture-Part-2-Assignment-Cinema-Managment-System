using System.ComponentModel.DataAnnotations;

namespace Cinema_Assignment.Model
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }
        public string MovieName { get; set; }
        public string Description { get; set; }
        public string MovieImagePath { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string MovieTrailerLink { get; set; }
        public bool IsPopular { get; set; }
        public bool IsNowShowing { get; set; }
        public bool IsComingSoon { get; set; }
    }
}
