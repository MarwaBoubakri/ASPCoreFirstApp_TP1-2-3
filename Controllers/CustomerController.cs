
using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _catalog;
        private readonly RentalDbContext _db;

        public CustomerController(ApplicationDbContext catalog, RentalDbContext rental)
        {
            _catalog = catalog;
            _db = rental;
        }

        public async Task<IActionResult> Index()
        {
            var query = _db.Customers
                .AsNoTracking()
                .Include(c => c.MembershipType)
                .OrderBy(c => c.Name);
            Console.WriteLine(query.ToQueryString());

            var customers = await query.ToListAsync();

            return View(customers);
        }

        public async Task<IActionResult> IndexSelect()
        {
            var customers = await _db.Customers
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new
                {
                    c.Name,
                    c.Email,
                    Membership = c.MembershipType!.Name,
                    Discount = c.MembershipType.DiscountPercent
                })
                .ToListAsync();

            return Json(customers);
        }

        public IActionResult Create()
        {
            LoadMemberships();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer c)
        {
            if (!ModelState.IsValid)
            {
                LoadMemberships();

                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return View(c);
            }

            bool membershipExists = await _db.MembershipTypes
                .AnyAsync(m => m.Id == c.MembershipTypeId);

            if (!membershipExists)
            {
                ModelState.AddModelError(
                    "MembershipTypeId",
                    "Le type d'abonnement sélectionné est invalide.");

                LoadMemberships();
                return View(c);
            }

            _db.Customers.Add(c);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> MovieCustomers(int id)
        {
            var movie = await _catalog.Movies
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
                return NotFound();

            var customers = await _db.Rentals
                .Where(r => r.MovieId == id)
                .Select(r => r.Customer)
                .Where(c => c != null)
                .Distinct()
                .OrderBy(c => c!.Name)
                .ToListAsync();

            var viewModel = new MovieCustomerViewModel
            {
                Movie = movie,
                Customers = customers!
            };

            return View(viewModel);
        }
        public async Task<IActionResult> CustomerDetails(int id)
        {
            var customer = await _db.Customers
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return Content("Client introuvable");

            return Content(customer.Name);
        }
        private void LoadMemberships()
        {
            ViewBag.Memberships = _db.MembershipTypes
                .AsNoTracking()
                .Select(m => new SelectListItem
                {
                    Text = m.Name,
                    Value = m.Id.ToString()
                })
                .ToList();
        }
    }
}
