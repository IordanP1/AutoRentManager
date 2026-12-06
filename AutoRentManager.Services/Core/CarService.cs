using AutoRentManager.Data.Data;
using AutoRentManager.Data.Models;
using AutoRentManager.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace AutoRentManager.Services.Core
{
    public class CarService : ICarService
    {
        private readonly ApplicationDbContext dbContext;
        public CarService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public void Add(Car car)
        {
            dbContext.Cars.Add(car);
            dbContext.SaveChanges();
        }

        public bool Delete(int id)
        {
            var car = GetById(id);
            if (car == null)
            {
                return false;
            }
            dbContext.Cars.Remove(car);
            dbContext.SaveChanges();
            return true;

        }

        public List<Car> GetAll()
        {
            return dbContext.Cars.ToList();
        }

        public Car? GetById(int id)
        {
            return dbContext.Cars.FirstOrDefault(c => c.Id == id);
        }

        public List<Car> SearchAndFilter(string? searchTerm, string? category, string? sortOrder, int page, int pageSize, out int totalCars)
        {
            var cars = dbContext.Cars.AsQueryable();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                cars = cars.Where(c=>
                c.Brand.Contains(searchTerm) || c.Model.Contains(searchTerm));
            }
            if (!string.IsNullOrWhiteSpace(category))
            {
                cars = cars.Where(c => c.Category.ToString() == category);
            }
            totalCars = cars.Count();
            
            cars = sortOrder switch
            {
                "price_asc" => cars.OrderBy(c => c.PricePerDay),
                "price_desc" => cars.OrderByDescending(c => c.PricePerDay),
                "year_asc" => cars.OrderByDescending(c => c.Year),
                "brand" => cars.OrderBy(c => c.Brand),
                _ => cars.OrderBy(c => c.Brand)
            };

            return cars
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public void Update(Car car)
        {
            dbContext.Cars.Update(car);
            dbContext.SaveChanges();
        }
    }
}
