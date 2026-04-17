using Microsoft.AspNetCore.Mvc;
using pr1blazorapi.Interfaces;
using pr1blazorapi.Requests;
using pr1blazorapi.Services;

namespace pr1blazorapi.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;
        public MovieController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpPost]
        [Route("createNewMovie")]
        public async Task<IActionResult> CreateNewMovie([FromBody] CreateNewMovie movieModel)
        {
            return await _movieService.CreateNewMovie(movieModel);
        }

        [HttpPut]
        [Route("updateMovie/{id_movie}")]
        public async Task<IActionResult> UpdateMovie( int id_movie, [FromBody] CreateNewMovie movieModel)
        {
            return await _movieService.UpdateMovie(id_movie, movieModel);
        }

        [HttpDelete]
        [Route("deleteMovie/{id_movie}")]
        public async Task<IActionResult> DeleteMovie(int id_movie)
        {
            return await _movieService.DeleteMovie(id_movie);
        }

        [HttpGet]
        [Route("getAllMovies")]
        public async Task<IActionResult> GetAllMovies()
        {
            return await _movieService.GetAllMovies();
        }

        [HttpGet]
        [Route("getMovie/{id_movie}")]
        public async Task<IActionResult> GetMovie(int id_movie)
        {
            return await _movieService.GetMovie(id_movie);
        }

        [HttpPost]
        [Route("uploadMoviePoster")]
        public async Task<IActionResult> UploadMoviePoster(IFormFile file)
        {
            return await _movieService.UploadMoviePoster(file);
        }
    }
}
