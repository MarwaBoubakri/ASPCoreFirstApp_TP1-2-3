using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;
using ASPCoreFirstApp.ViewModels;

namespace ASPCoreFirstApp.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly RentalService _rentalService;
        private readonly RentalDbContext _rentalDb;
        private readonly ReviewService _reviewService;

        public MovieController(RentalDbContext rentalContext, ReviewService reviewService , ApplicationDbContext context,RentalService rentalService)
        {
            _db = context;
            _rentalService = rentalService;
            _rentalDb = rentalContext ;
            _reviewService = reviewService ;
        }

        public async Task<IActionResult> Index(
            string? sortOrder,
            int page = 1,
            int pageSize = 5)
        {
            ViewData["NameSort"] = sortOrder == "name" ? "name_desc" : "name";

            ViewData["GenreSort"] = sortOrder == "genre" ? "genre_desc" : "genre";

            IQueryable<Movie> query = _db.Movies
                .Include(m => m.Genre)
                .AsNoTracking();

            query = sortOrder switch
            {
                "name" => query.OrderBy(m => m.Name),
                "name_desc" => query.OrderByDescending(m => m.Name),

                "genre" => query.OrderBy(m => m.Genre!.Name),
                "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),

                _ => query.OrderBy(m => m.Id)
            };

            int totalMovies = await query.CountAsync();

            pageSize = Math.Clamp(pageSize, 1, 50);

            int totalPages = (int)Math.Ceiling(totalMovies / (double)pageSize);

            page = Math.Clamp(page, 1, Math.Max(totalPages, 1));

            var movies = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = totalPages;
            ViewBag.SortOrder = sortOrder;

            return View(movies);
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _db.Movies
                .AsNoTracking()
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
                return NotFound();

            var reviews = await _reviewService.GetByMovieIdAsync(movie.Id);

            var average = await _reviewService.GetAverageRatingAsync(movie.Id);

            ViewBag.Customers = await _rentalDb.Customers
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            var vm = new MovieDetailsViewModel
            {
                Movie = movie,
                Reviews = reviews,
                AverageRating = average
            };

            return View(vm);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadGenres();

            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            if (!await _db.Genres.AnyAsync(g => g.Id == movie.GenreId))
            {
                ModelState.AddModelError("GenreId", "Genre invalide.");
            }

            if (!ModelState.IsValid)
            {
                await LoadGenres();
                return View(movie);
            }

            _db.Movies.Add(movie);

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _db.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            await LoadGenres();

            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,GenreId,IsAvailable")] Movie movie)
        {
            if (id != movie.Id)
                return BadRequest();

            var existingMovie = await _db.Movies.FindAsync(id);

            if (existingMovie == null)
                return NotFound();

            if (!await _db.Genres.AnyAsync(g => g.Id == movie.GenreId))
            {
                ModelState.AddModelError("GenreId", "Genre invalide.");
            }

            if (!ModelState.IsValid)
            {
                await LoadGenres();
                return View(movie);
            }

            existingMovie.Name = movie.Name;
            existingMovie.GenreId = movie.GenreId;
            existingMovie.IsAvailable = movie.IsAvailable;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Movies.AnyAsync(m => m.Id == id))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _db.Movies
                .Include(m => m.Genre)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            _db.Movies.Remove(movie);

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadGenres()
        {
            ViewBag.Genres = await _db.Genres
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .Select(g => new SelectListItem
                {
                    Text = g.Name,
                    Value = g.Id.ToString()
                })
                .ToListAsync();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int movieId, int customerId)
        {
            var result = await _rentalService.RentAsync(movieId,customerId);

            TempData[result.Success ? "Success" : "Error"] =
                result.Message;

            return RedirectToAction(nameof(Details),new { id = movieId });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(AddReviewViewModel vm)
        {
            var movieExists = await _db.Movies
                .AnyAsync(m => m.Id == vm.MovieId);

            if (!movieExists)
                return NotFound();

            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] =
                    "Vérifiez la note et le commentaire saisis.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = vm.MovieId }
                );
            }

            var review = new Review
            {
                MovieId = vm.MovieId,
                Rating = vm.Rating,
                Comment = vm.Comment,
                CreatedAt = DateTime.UtcNow
            };

            await _reviewService.CreateAsync(review);

            TempData["ReviewSuccess"] = "Votre avis a été enregistré.";

            return RedirectToAction(
                nameof(Details),
                new { id = vm.MovieId }
            );
        }
    }
}