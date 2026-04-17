using Microsoft.AspNetCore.Mvc;

namespace pr1blazorapi.Interfaces
{
    public interface IGenreService
    {
        Task<IActionResult> GetGenres();
    }
}
