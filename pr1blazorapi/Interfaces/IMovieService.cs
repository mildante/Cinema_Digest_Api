using Microsoft.AspNetCore.Mvc;
using pr1blazorapi.Requests;

namespace pr1blazorapi.Interfaces
{
    public interface IMovieService
    {       
        Task<IActionResult> CreateNewMovie(CreateNewMovie movieModel);
        Task<IActionResult> UpdateMovie(int id_movie, CreateNewMovie movieModel);
        Task<IActionResult> GetAllMovies();
        Task<IActionResult> GetMovie(int id_movie);
        Task<IActionResult> DeleteMovie(int id_movie);
        Task<IActionResult> UploadMoviePoster(IFormFile file);

    }
}
