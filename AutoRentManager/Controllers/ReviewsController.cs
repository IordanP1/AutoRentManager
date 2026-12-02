using AutoRentManager.Data.Data;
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

        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var review = dbContext.Reviews.Find(id);
            if (review == null)
            {
                return NotFound();
            }
            dbContext.Reviews.Remove(review);
            dbContext.SaveChanges();
            return RedirectToAction("Index", new { carId = review.CarId });
        }
    }
}
