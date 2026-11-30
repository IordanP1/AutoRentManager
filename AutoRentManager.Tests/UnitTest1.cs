using AutoRentManager.Data.Data;
using AutoRentManager.Data.Models;
using AutoRentManager.Services.Core;
using Microsoft.EntityFrameworkCore;

namespace AutoRentManager.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void GetByID_ShouldReturnCarWhenCarExists()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            var car = new Car
            {
                Brand = "Bmw",
                Model = "330d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/car.jpg"
            };

            dbContext.Cars.Add(car);
            dbContext.SaveChanges();

            var carService = new CarService(dbContext);

            var result = carService.GetById(car.Id);

            Assert.NotNull(result);
            Assert.Equal("Bmw", result.Brand);
            Assert.Equal("330d", result.Model);
            Assert.Equal(2020, result.Year);
            Assert.Equal("CA1234AB", result.RegistrationNumber);
            Assert.Equal(100, result.PricePerDay);
            Assert.Equal("https://example.com/car.jpg", result.ImageUrl);

        }
        [Fact]
        public void GetByID_ShouldReturnNullWhenCarDoesNotExist()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            using var dbContext = new ApplicationDbContext(options);
            var carService = new CarService(dbContext);
            var result = carService.GetById(999);
            Assert.Null(result);
        }
        [Fact]
        public void GetAll_ShouldReturnAllCars()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;
            using var dbContext = new ApplicationDbContext(options);
            var car1 = new Car
            {
                Brand = "Bmw",
                Model = "330d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/car1.jpg"
            };
            var car2 = new Car
            {
                Brand = "Audi",
                Model = "A4",
                Year = 2021,
                RegistrationNumber = "CA5678CD",
                PricePerDay = 120,
                ImageUrl = "https://example.com/car2.jpg"
            };
            dbContext.Cars.AddRange(car1, car2);
            dbContext.SaveChanges();
            var carService = new CarService(dbContext);
            var result = carService.GetAll();
            Assert.Equal(2, result.Count);
        }
    }
}
