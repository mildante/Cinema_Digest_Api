using Microsoft.AspNetCore.Mvc;
using pr1blazorapi.Data;
using pr1blazorapi.Interfaces;

namespace pr1blazorapi.Services
{
    public class GenreService : IGenreService
    {
        private readonly ContextDb _ContextDb;
        public GenreService(ContextDb ContextDb)
        {
            _ContextDb = ContextDb;
        }
        public async Task<IActionResult> GetGenres()
        {
            var listGenres = _ContextDb.Genres.ToList();

            return new OkObjectResult(new
            {
                status = true,
                list = listGenres
            });
        }
    }
}
