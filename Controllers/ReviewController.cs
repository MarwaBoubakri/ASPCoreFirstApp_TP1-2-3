using Microsoft.AspNetCore.Mvc;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;

namespace ASPCoreFirstApp.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ReviewService _reviewService;

        public ReviewController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _reviewService.GetAllAsync();

            return View(reviews);
        }

        public async Task<IActionResult> ByMovie(int id)
        {
            var reviews = await _reviewService.GetByMovieIdAsync(id);

            return View("Index", reviews);
        }

        [HttpGet]
        public IActionResult Create(int movieId)
        {
            return View(new Review { MovieId = movieId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            if (review.Rating < 1 || review.Rating > 5)
            {
                ModelState.AddModelError("Rating","La note doit être comprise entre 1 et 5.");
            }

            if (!ModelState.IsValid)
                return View(review);


            await _reviewService.CreateAsync(review);

            return RedirectToAction(
                nameof(ByMovie),
                new { id = review.MovieId }
            );
        }
    }
}