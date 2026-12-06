using AutoRentManager.Data.Data;
using AutoRentManager.Data.Models;
using AutoRentManager.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRentManager.Controllers
{
    public class CarsController : Controller
    {
        private readonly ICarService carService;
        private readonly IReviewService reviewService;
        public CarsController(ICarService carService, IReviewService reviewService)
        {
            this.carService = carService;
            this.reviewService = reviewService;
        }
        public IActionResult Index(string? searchTerm, string? category, string? sortOrder, int page = 1)
        {
            int pageSize = 6;

            if (page<1)
            {
                page = 1;
            }

            var cars = carService.SearchAndFilter(searchTerm, category, sortOrder, page, pageSize, out int totalCars);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCars / pageSize);
            ViewBag.SearchTerm = searchTerm;
            ViewBag.Category = category;
            ViewBag.SortOrder = sortOrder;

            return View(cars);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Car car)
        {
           
            if (!ModelState.IsValid)
            {
                return View(car);
            }
            carService.Add(car);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var car = carService.GetById(id);
            if (car == null)
            {
                return NotFound();
            }
            var ratingSummary = reviewService.GetRatingSummary(id);
            ViewBag.AverageRating = ratingSummary.AverageRating;
            ViewBag.ReviewCount = ratingSummary.ReviewCount;

            return View(car);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var car = carService.GetById(id);
            if (car == null)
            {
                return NotFound();
            }
            return View(car);
        }   

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id, Car car)
        {
            if (id!=car.Id)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(car);
            }
            carService.Update(car);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var car = carService.GetById(id);
            if (car == null)
            {
                return NotFound();
            }
            return View(car);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConformation(int id)
        {
           bool isDelleted = carService.Delete(id);
            if (!isDelleted)
            {
                return NotFound();
            }

            return RedirectToAction("Index");
        }
    }
}
