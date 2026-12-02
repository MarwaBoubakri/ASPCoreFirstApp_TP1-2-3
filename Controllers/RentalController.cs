using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;

namespace ASPCoreFirstApp.Controllers
{
    public class RentalController : Controller
    {
        private readonly ApplicationDbContext _catalog;
        private readonly RentalDbContext _rental;

        public RentalController(ApplicationDbContext catalog, RentalDbContext rental)
        {
            _catalog = catalog;
            _rental = rental;
        }
        
        public async Task<IActionResult> Index()
        {
            var rentals = await _rental.Rentals
                .AsNoTracking()
                .Include(r => r.Customer)
                .OrderByDescending(r => r.RentedAt)
                .ToListAsync();

            var movieIds = rentals
                .Select(r => r.MovieId)
                .Distinct()
                .ToList();

            var movies = await _catalog.Movies
                .AsNoTracking()
                .Where(m => movieIds.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, m => m.Name);

            ViewBag.Movies = movies;

            return View(rentals);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int movieId)
        {
            var movie = await _catalog.Movies
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie == null)
                return NotFound("Film introuvable.");

            if (!movie.IsAvailable)
                return BadRequest("Ce film n'est plus disponible.");

            var vm = new RentalCreateViewModel
            {
                MovieId = movie.Id,
                MovieName = movie.Name
            };

            await LoadCustomers(vm);

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            RentalCreateViewModel vm)
        {
            var movie = await _catalog.Movies
                .FirstOrDefaultAsync(m => m.Id == vm.MovieId);

            if (movie == null)
                return NotFound("Film introuvable.");

            if (!movie.IsAvailable)
            {
                ModelState.AddModelError(
                    "",
                    "Ce film vient d'être réservé par un autre client."
                );
            }

            var customerExists = await _rental.Customers
                .AnyAsync(c => c.Id == vm.CustomerId);

            if (!customerExists)
            {
                ModelState.AddModelError(
                    "CustomerId",
                    "Client introuvable."
                );
            }

            if (!ModelState.IsValid)
            {
                vm.MovieName = movie.Name;
                await LoadCustomers(vm);
                return View(vm);
            }

            var rental = new Rental
            {
                MovieId = movie.Id,
                CustomerId = vm.CustomerId,
                RentedAt = DateTime.UtcNow
            };

            _rental.Rentals.Add(rental);

            await _rental.SaveChangesAsync();

            try
            {
                movie.IsAvailable = false;

                await _catalog.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                _rental.Rentals.Remove(rental);
                await _rental.SaveChangesAsync();

                ModelState.AddModelError(
                    "",
                    "Ce film vient d'être réservé par un autre client."
                );

                vm.MovieName = movie.Name;
                await LoadCustomers(vm);

                return View(vm);
            }
            catch
            {
                _rental.Rentals.Remove(rental);
                await _rental.SaveChangesAsync();

                throw;
            }

            TempData["Success"] =
                "La réservation a été effectuée avec succès.";

            return RedirectToAction("Index", "Movie");
        }

        private async Task LoadCustomers(
            RentalCreateViewModel vm)
        {
            vm.Customers = await _rental.Customers
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToListAsync();
        }
    }
}