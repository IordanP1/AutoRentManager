using AutoRentManager.Data.Data;
using AutoRentManager.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoRentManager.Controllers
{
    public class ReviewsController:Controller
    {
        private readonly ApplicationDbContext dbContext;
        public ReviewsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index(int carId)
        {
            var reviews = dbContext.Reviews
                 .Include(r => r.Car)
                 .Where(r => r.CarId == carId)
                 .OrderByDescending(r => r.CreatedOn)
                 .ToList();

            ViewBag.CarId = carId;
            return View(reviews);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var review = dbContext.Reviews.Find(id);
            if (review == null)
            {
                return NotFound();
            }
            int carId = review.CarId;
            dbContext.Reviews.Remove(review);
            dbContext.SaveChanges();

            return RedirectToAction("Index", new {carId});
        }

        [HttpGet]
        public IActionResult Create(int carId)
        {
            var car  = dbContext.Cars.Find(carId);
            if (car==null)
            {
                return NotFound();
            }

            ViewBag.CarId = carId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Review review)
        {
            var car = dbContext.Cars.Find(review.CarId);
            if (car == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.CarId = review.CarId;
                return View(review);
            }

            review.CreatedOn = DateTime.UtcNow;

            dbContext.Reviews.Add(review);
            dbContext.SaveChanges();

            return RedirectToAction("Index", new { carId = review.CarId });
        }
    }
}
