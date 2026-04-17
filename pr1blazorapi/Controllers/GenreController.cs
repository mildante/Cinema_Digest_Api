using Microsoft.AspNetCore.Mvc;
using pr1blazorapi.Interfaces;
using pr1blazorapi.Services;

namespace pr1blazorapi.Controllers
{
    public class GenreController : Controller
    {
        private readonly IGenreService _genreService;
        public GenreController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        [HttpGet]
        [Route("getGenres")]
        public async Task<IActionResult> GetGenres()
        {
            return await _genreService.GetGenres();
        }
    }
}
