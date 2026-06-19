using Cinema_Assignment.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Assignment.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class MainPageController : Controller
    {
        public IConfiguration configuration { get; set; }

        public AppDbContext db;

        public MainPageController(IConfiguration _configuration, AppDbContext _db)
        {
            this.configuration = _configuration;
            this.db = _db;
        }

        [HttpGet]
        public IActionResult GetAllMovies()
        {
            var movies = db.MovieTable
                .OrderByDescending(m => m.ReleaseDate)
                .Select(m => new
                {
                    m.MovieId,
                    m.MovieName,
                    m.Description,
                    m.MovieImagePath,
                    m.ReleaseDate,
                    m.MovieTrailerLink
                })
                .ToList();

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
        public IActionResult GetPopular()
        {
            var movies = db.MovieTable
                .Where(m => m.IsPopular)
                .OrderByDescending(m => m.ReleaseDate)
                .Select(m => new
                {
                    m.MovieId,
                    m.MovieName,
                    m.Description,
                    m.MovieImagePath,
                    m.ReleaseDate,
                    m.MovieTrailerLink
                })
                .ToList();

            return Ok(movies);
        }

        [HttpGet]
        public IActionResult GetNowShowing()
        {
            var movies = db.MovieTable
                .Where(m => m.IsNowShowing)
                .OrderByDescending(m => m.ReleaseDate)
                .Select(m => new
                {
                    m.MovieId,
                    m.MovieName,
                    m.Description,
                    m.MovieImagePath,
                    m.ReleaseDate,
                    m.MovieTrailerLink
                })
                .ToList();

            return Ok(movies);
        }

        [HttpGet]
        public IActionResult GetComingSoon()
        {
            var movies = db.MovieTable
                .Where(m => m.IsComingSoon)
                .OrderBy(m => m.ReleaseDate)
                .Select(m => new
                {
                    m.MovieId,
                    m.MovieName,
                    m.Description,
                    m.MovieImagePath,
                    m.ReleaseDate,
                    m.MovieTrailerLink
                })
                .ToList();

            return Ok(movies);
        }
    }
}
