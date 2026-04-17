using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pr1blazorapi.Data;
using pr1blazorapi.Interfaces;
using pr1blazorapi.Models;
using pr1blazorapi.Requests;

namespace pr1blazorapi.Services
{
    public class MovieService : IMovieService
    {
        private readonly ContextDb _ContextDb;
        private readonly IWebHostEnvironment _environment;

        public MovieService(ContextDb ContextDb, IWebHostEnvironment environment)
        {
            _ContextDb = ContextDb;
            _environment = environment;
        }
        public async Task<IActionResult> CreateNewMovie(CreateNewMovie movieModel)
        {
            var newMovie = new Movie()
            {
                name = movieModel.name,
                description = movieModel.description,
                year = movieModel.year,
                rating = movieModel.rating,
                imageUrl = movieModel.imageUrl,
                genre_id = movieModel.genre_id
            };

            await _ContextDb.AddAsync(newMovie);
            await _ContextDb.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });
        }
        public async Task<IActionResult> UpdateMovie(int id_movie, CreateNewMovie movieModel)
        {
            var movie = await _ContextDb.Movies.FirstOrDefaultAsync(x => x.id_movie == id_movie);
            if (movie == null)
                return new OkObjectResult(new { status = false });

            movie.name = movieModel.name;
            movie.description = movieModel.description;
            movie.year = movieModel.year;
            movie.rating = movieModel.rating;
            movie.imageUrl = movieModel.imageUrl;
            movie.genre_id = movieModel.genre_id;

            await _ContextDb.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });
        }
        public async Task<IActionResult> GetAllMovies()
        {
            var listMovies = await _ContextDb.Movies.ToListAsync();
            return new OkObjectResult(new
            {
                status = true,
                list = listMovies
            });
        }
        public async Task<IActionResult> GetMovie(int id_movie)
        {
            var movie = await _ContextDb.Movies.FirstOrDefaultAsync(x => x.id_movie == id_movie);
            if (movie == null)
                return new OkObjectResult(new { status = false });

            return new OkObjectResult(new
            {
                status = true,
                movie
            });
        }
        

        public async Task<IActionResult> DeleteMovie(int id_movie)
        {
            var movie = await _ContextDb.Movies.FirstOrDefaultAsync(x => x.id_movie == id_movie);
            if (movie == null)
                return new OkObjectResult(new { status = false });

            _ContextDb.Remove(movie);
            await _ContextDb.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });
        }

        public async Task<IActionResult> UploadMoviePoster(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return new OkObjectResult(new
                {
                    status = false,
                    message = "Файл не выбран"
                });
            }

            var fileName = file.FileName;

            var imagesFolder = Path.Combine(_environment.WebRootPath, "images");

            var filePath = Path.Combine(imagesFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return new OkObjectResult(new
            {
                status = true,
                imageUrl = $"http://localhost:5187/images/{fileName}"
            });
        }
    }
}
