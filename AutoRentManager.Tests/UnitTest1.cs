using AutoRentManager.Data.Data;
using AutoRentManager.Data.Models;
using AutoRentManager.Services.Core;
using Microsoft.EntityFrameworkCore;
using AutoRentManager.Data.Enums;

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
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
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

        [Fact]
        public void Add_ShouldAddCar()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var dbContext = new ApplicationDbContext(options);

            var carService = new CarService(dbContext);

            var car = new Car
            {
                Brand = "Mercedes",
                Model = "C220",
                Year = 2022,
                RegistrationNumber = "CB0000AA",
                PricePerDay = 50,
                ImageUrl = "https://example.com/mercedes.jpg"
            };

            carService.Add(car);

            var result = dbContext.Cars.FirstOrDefault(c => c.Id == car.Id);

            Assert.NotNull(result);
            Assert.Equal("Mercedes", result.Brand);
            Assert.Equal("C220", result.Model);
            Assert.Equal(2022, result.Year);
            Assert.Equal(50, result.PricePerDay);
            Assert.Equal("https://example.com/mercedes.jpg", result.ImageUrl);
        }
        [Fact]
        public void Delete_ShoudDeleteCar()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            var car = new Car
            {
                Brand = "Audi",
                Model = "A6",
                Year = 2021,
                RegistrationNumber = "CB1234AB",
                PricePerDay = 130,
                ImageUrl = "https://example.com/audi.jpg"
            };
            dbContext.Cars.Add(car);
            dbContext.SaveChanges();

            var carService = new CarService(dbContext);

            var result = carService.Delete(car.Id);

            Assert.True(result);
            Assert.Null(dbContext.Cars.Find(car.Id));
        }
        [Fact]
        public void Delete_ShouldReturnFalseWhenCarDoesNotExist()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var dbContext = new ApplicationDbContext(options);

            var carService = new CarService(dbContext);
            var result = carService.Delete(999);
            Assert.False(result);
            Assert.Empty(dbContext.Cars);
        }
        [Fact]
        public void Update_ShouldUpdateCar()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            var car = new Car
            {
                Brand = "BMW",
                Model = "320d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/bmw.jpg"
            };
            dbContext.Cars.Add(car);
            dbContext.SaveChanges();

            var carService = new CarService(dbContext);

            car.Brand = "VW";
            car.Model = "Passat";
            car.PricePerDay = 130;

            carService.Update(car);

            var result = dbContext.Cars.Find(car.Id);

            Assert.NotNull(result);
            Assert.Equal("VW", result.Brand);
            Assert.Equal("Passat", result.Model);
            Assert.Equal(130, result.PricePerDay);

        }
        [Fact]
        public void GetAll_ShouldReturnEmptyListWhenNoCarExist()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);
            var carService = new CarService(dbContext);
            var result = carService.GetAll();

            Assert.NotNull(result);
            Assert.Empty(result);
        }
        [Fact]
        public void SearchAndFilter_ShouldSearchByBrand()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                 .Options;

            using var dbContext = new ApplicationDbContext(options);

            dbContext.Cars.AddRange(
               new Car
               {
                   Brand = "BMW",
                   Model = "330d",
                   Year = 2020,
                   RegistrationNumber = "CA1234AB",
                   PricePerDay = 100,
                   ImageUrl = "https://example.com/bmw.jpg"

               },
                new Car
                {
                    Brand = "Audi",
                    Model = "A4",
                    Year = 2021,
                    RegistrationNumber = "CA5678CD",
                    PricePerDay = 120,
                    ImageUrl = "https://example.com/audi.jpg"
                }
               );
            dbContext.SaveChanges();
            var carService = new CarService(dbContext);
            var result = carService.SearchAndFilter(
                "BMW",null,null,1,10,out int totalCars);

            Assert.Single(result);
            Assert.Equal(1, totalCars);
            Assert.Equal("BMW", result[0].Brand);
        }
        [Fact]
        public void SearchAndFilter_ShouldSearchByModel()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
             .Options;

            using var dbContext = new ApplicationDbContext(options);

            dbContext.Cars.AddRange(
               new Car
               {
                   Brand = "BMW",
                   Model = "330d",
                   Year = 2020,
                   RegistrationNumber = "CA1234AB",
                   PricePerDay = 100,
                   ImageUrl = "https://example.com/bmw.jpg"

               },
                new Car
                {
                    Brand = "Audi",
                    Model = "A4",
                    Year = 2021,
                    RegistrationNumber = "CA5678CD",
                    PricePerDay = 120,
                    ImageUrl = "https://example.com/audi.jpg"
                }
               );
            dbContext.SaveChanges();

            var carService = new CarService(dbContext);

            var result = carService.SearchAndFilter(
                "330d", null, null, 1, 10, out int totalCars);

            Assert.Single(result);
            Assert.Equal(1, totalCars);
            Assert.Equal("330d", result[0].Model);
        }
        [Fact]
        public void SearchAndFilter_ShouldFilterByCategory()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            dbContext.Cars.AddRange(
               new Car
               {
                   Brand = "BMW",
                   Model = "X5",
                   Year = 2020,
                   Category = CarCategoryType.CarCategoryTypes.SUV,
                   RegistrationNumber = "CA1234AB",
                   PricePerDay = 150,
                   ImageUrl = "https://example.com/bmw.jpg"

               },
                new Car
                {
                    Brand = "Audi",
                    Model = "A4",
                    Year = 2021,
                    Category = CarCategoryType.CarCategoryTypes.Economy,
                    RegistrationNumber = "CA5678CD",
                    PricePerDay = 120,
                    ImageUrl = "https://example.com/audi.jpg"
                }
               );
            dbContext.SaveChanges();

            var carService = new CarService(dbContext);

            var result = carService.SearchAndFilter(
                null, "SUV", null, 1, 10, out int totalCars);

            Assert.Single(result);
            Assert.Equal(1, totalCars);
            Assert.Equal("BMW", result[0].Brand);
        }
        [Fact]
        public void SearchAndFilter_ShouldSortByPriceAscending()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            dbContext.Cars.AddRange(
               new Car
               {
                   Brand = "BMW",
                   Model = "X5",
                   Year = 2020,
                   RegistrationNumber = "CA1234AB",
                   PricePerDay = 150,
                   ImageUrl = "https://example.com/bmw.jpg"

               },
                new Car
                {
                    Brand = "Audi",
                    Model = "A4",
                    RegistrationNumber = "CA5678CD",
                    PricePerDay = 120,
                    ImageUrl = "https://example.com/audi.jpg"
                }
               );
            dbContext.SaveChanges();

            var carService = new CarService(dbContext);

            var result = carService.SearchAndFilter(
                null, null, "price_asc", 1, 10, out int totalCars);

            Assert.Equal("Audi", result[0].Brand);
            Assert.Equal("BMW", result[1].Brand);
            Assert.Equal(2, totalCars);

        }

        [Fact]
        public void SearchAndFilter_ShouldSortByPriceDescending()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            dbContext.Cars.AddRange(
               new Car
               {
                   Brand = "BMW",
                   Model = "X5",
                   Year = 2020,
                   RegistrationNumber = "CA1234AB",
                   PricePerDay = 150,
                   ImageUrl = "https://example.com/bmw.jpg"

               },
                new Car
                {
                    Brand = "Audi",
                    Model = "A4",
                    Year = 2021,
                    RegistrationNumber = "CA5678CD",
                    PricePerDay = 120,
                    ImageUrl = "https://example.com/audi.jpg"
                }
               );
            dbContext.SaveChanges();

            var carService = new CarService(dbContext);

            var result = carService.SearchAndFilter(
                null, null, "price_desc", 1, 10, out int totalCars);

            Assert.Equal("BMW", result[0].Brand);
            Assert.Equal("Audi", result[1].Brand);
            Assert.Equal(2, totalCars);

        }

        [Fact]
        public void SearchAndFilter_ShouldSortByYearAscending()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            dbContext.Cars.AddRange(
               new Car
               {
                   Brand = "BMW",
                   Model = "X5",
                   Year = 2020,
                   RegistrationNumber = "CA1234AB",
                   PricePerDay = 150,
                   ImageUrl = "https://example.com/bmw.jpg"

               },
                new Car
                {
                    Brand = "Audi",
                    Model = "A4",
                    Year = 2021,
                    RegistrationNumber = "CA5678CD",
                    PricePerDay = 120,
                    ImageUrl = "https://example.com/audi.jpg"
                }
               );
            dbContext.SaveChanges();

            var carService = new CarService(dbContext);

            var result = carService.SearchAndFilter(
                null, null, "year_asc", 1, 10, out int totalCars);

            Assert.Equal("Audi", result[0].Brand);
            Assert.Equal("BMW", result[1].Brand);
            Assert.Equal(2, totalCars);

        }

        [Fact]
        public void SearchAndFilter_ShouldSortByBrand()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            dbContext.Cars.AddRange(
               new Car
               {
                   Brand = "BMW",
                   Model = "X5",
                   Year = 2020,
                   RegistrationNumber = "CA1234AB",
                   PricePerDay = 150,
                   ImageUrl = "https://example.com/bmw.jpg"

               },
                new Car
                {
                    Brand = "Audi",
                    Model = "A4",
                    Year = 2021,
                    RegistrationNumber = "CA5678CD",
                    PricePerDay = 120,
                    ImageUrl = "https://example.com/audi.jpg"
                }
               );
            dbContext.SaveChanges();

            var carService = new CarService(dbContext);

            var result = carService.SearchAndFilter(
                null, null, "brand", 1, 10, out int totalCars);

            Assert.Equal("Audi", result[0].Brand);
            Assert.Equal("BMW", result[1].Brand);
            Assert.Equal(2, totalCars);

        }
        [Fact]
        public void SearchAndFilter_ShouldUseDefaultSorting()

        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            dbContext.Cars.AddRange(
               new Car
               {
                   Brand = "BMW",
                   Model = "X5",
                   Year = 2020,
                   RegistrationNumber = "CA1234AB",
                   PricePerDay = 150,
                   ImageUrl = "https://example.com/bmw.jpg"

               },
                new Car
                {
                    Brand = "Audi",
                    Model = "A4",
                    Year = 2021,
                    RegistrationNumber = "CA5678CD",
                    PricePerDay = 120,
                    ImageUrl = "https://example.com/audi.jpg"
                }
               );
            dbContext.SaveChanges();

            var carService = new CarService(dbContext);

            var result = carService.SearchAndFilter(
                null, null, null, 1, 10, out int totalCars);

            Assert.Equal("Audi", result[0].Brand);
            Assert.Equal("BMW", result[1].Brand);
            Assert.Equal(2, totalCars);

        }
        [Fact]
        public void SearchAndFilter_ShouldReturnCarsFromSecondPage()

        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            dbContext.Cars.AddRange(
               new Car
               {
                   Brand = "BMW",
                   Model = "X5",
                   Year = 2020,
                   RegistrationNumber = "CA1234AB",
                   PricePerDay = 150,
                   ImageUrl = "https://example.com/bmw.jpg"

               },
                new Car
                {
                    Brand = "Audi",
                    Model = "A4",
                    Year = 2021,
                    RegistrationNumber = "CA5678CD",
                    PricePerDay = 120,
                    ImageUrl = "https://example.com/audi.jpg"
                },
                new Car
                {
                    Brand = "Mercedes",
                    Model = "C220",
                    Year = 2022,
                    RegistrationNumber = "CB0000AA",
                    PricePerDay = 50,
                    ImageUrl = "https://example.com/mercedes.jpg"
                }
               );
            dbContext.SaveChanges();

            var carService = new CarService(dbContext);

            var result = carService.SearchAndFilter(
                null, null, null, 2, 1, out int totalCars);

            Assert.Single(result);
            Assert.Equal("BMW", result[0].Brand);
            Assert.Equal(3, totalCars);

        }
        [Fact]
        public void SearchAndFilter_ShouldReturnEmptyList_WhenNoCarsExist()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            var carSetvice = new CarService(dbContext);

            var result = carSetvice.SearchAndFilter(
                null,null,null,1,10,out int totalCars);

            Assert.Empty(result);
            Assert.Equal(0, totalCars);
        }
        [Fact]
        public void SearchAndFilter_ShouldReturnEmptyList_WhenSearchDoesNotMatch()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            dbContext.Cars.AddRange(
               new Car
               {
                   Brand = "BMW",
                   Model = "X5",
                   Year = 2020,
                   RegistrationNumber = "CA1234AB",
                   PricePerDay = 150,
                   ImageUrl = "https://example.com/bmw.jpg"
               });

            dbContext.SaveChanges();
            var carService = new CarService(dbContext);
            var result = carService.SearchAndFilter(
                "Mercedes",null,null,1,10,out int totalCars);

            Assert.Empty(result);
            Assert.Equal(0, totalCars);
        }
        [Fact]
        public void SearchAndFilter_ShouldReturnAllCars_WhenCategoryIsNull()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var dbContext = new ApplicationDbContext(options);
            dbContext.Cars.AddRange(
               new Car
               {
                   Brand = "BMW",
                   Model = "X5",
                   Year = 2020,
                   Category = CarCategoryType.CarCategoryTypes.SUV,
                   RegistrationNumber = "CA1234AB",
                   PricePerDay = 150,
                   ImageUrl = "https://example.com/bmw.jpg"
               },
                new Car
                {
                    Brand = "Audi",
                    Model = "A4",
                    Year = 2021,
                    Category = CarCategoryType.CarCategoryTypes.Economy,
                    RegistrationNumber = "CA5678CD",
                    PricePerDay = 120,
                    ImageUrl = "https://example.com/audi.jpg"
                }
               );
            dbContext.SaveChanges();
            var carService = new CarService(dbContext);
            var result = carService.SearchAndFilter(
                null, null, null, 1, 10, out int totalCars);
            Assert.Equal(2, result.Count);
            Assert.Equal(2, totalCars);
        }
        [Fact]
        public void SearchAndFilter_ShouldUseDefaultSorting_WhenSortOrderIsInvalid()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var dbContext = new ApplicationDbContext(options);
            dbContext.Cars.AddRange(
               new Car
               {
                   Brand = "BMW",
                   Model = "X5",
                   Year = 2020,
                   Category = CarCategoryType.CarCategoryTypes.SUV,
                   RegistrationNumber = "CA1234AB",
                   PricePerDay = 150,
                   ImageUrl = "https://example.com/bmw.jpg"
               },
                new Car
                {
                    Brand = "Audi",
                    Model = "A4",
                    Year = 2021,
                    Category = CarCategoryType.CarCategoryTypes.Economy,
                    RegistrationNumber = "CA5678CD",
                    PricePerDay = 120,
                    ImageUrl = "https://example.com/audi.jpg"
                }
               );
            dbContext.SaveChanges();
            var carService = new CarService(dbContext);
            var result = carService.SearchAndFilter(
                null, null, "InvalidSortOrder", 1, 10, out int totalCars);

            Assert.Equal("Audi", result[0].Brand);
            Assert.Equal("BMW", result[1].Brand);
            Assert.Equal(2, totalCars);
        }

    }
}
