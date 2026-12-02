using AutoRentManager.Data.Data;
using AutoRentManager.Data.Models;
using AutoRentManager.Services.Core;
using Microsoft.EntityFrameworkCore;

namespace AutoRentManager.Tests.Services
{
    public class ReservationServiceTests
    {
        [Fact]
        public void CreateReservation_ShouldReturnFalseWhenCarDoesNotExist()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            var reservationServices = new ReservationService(dbContext);

            var result = reservationServices.CreateReservation(
                999,
                "Ivan",
                "Ivanov",
                "ivan@test.com",
                "01111111",
                DateTime.Today,
                DateTime.Today.AddDays(5));

            Assert.False(result.Success);
            Assert.Equal("Car not found!", result.ErrorMessage);
            Assert.Empty(dbContext.Reservations);

        }
        [Fact]
        public void CreateReservation_ShouldReturnFalseWhenRequiredFieldsAreMissing()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
             .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
             .Options;

            using var dbContext = new ApplicationDbContext(options);

            var reservationServices = new ReservationService(dbContext);

            var car = new Car
            {
                Brand = "BMW",
                Model = "330d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/bmw.jpg"
            };

            dbContext.Cars.Add(car);
            dbContext.SaveChanges();

            var result = reservationServices.CreateReservation(
                car.Id,
                "",
                "Ivanov",
                "ivan@test.com",
                "08911111",
                DateTime.Now,
                DateTime.Today.AddDays(4));

            Assert.False(result.Success);
            Assert.Equal("All fields are required!", result.ErrorMessage);
            Assert.Empty(dbContext.Reservations);

        }
        [Fact]
        public void CreateReservation_ShouldReturnFalseWhenPhoneNumberIsInvalid()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

            using var dbContext = new ApplicationDbContext(options);
            var car = new Car
            {
                Brand = "BMW",
                Model = "330d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/bmw.jpg"
            };

            dbContext.Cars.Add(car);
            dbContext.SaveChanges();

            var reservationService = new ReservationService(dbContext);

            var result = reservationService.CreateReservation(
                car.Id,
                "Ivan",
                "Ivanov",
                "ivan@test.com",
                "12345",
                DateTime.Now,
                DateTime.Today.AddDays(4));

            Assert.False(result.Success);
            Assert.Equal("Phone number must contain exactly 10 digits!", result.ErrorMessage);
            Assert.Empty(dbContext.Reservations);

        }
        [Fact]
        public void CreateReservation_ShouldReturnFalseWhenEndDateIsBeforeStartDate()
        {
            var option = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(option);

            var car = new Car
            {
                Brand = "BMW",
                Model = "330d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/bmw.jpg"
            };

            dbContext.Cars.Add(car);
            dbContext.SaveChanges();

            var reservationService = new ReservationService(dbContext);

            var result = reservationService.CreateReservation(
                car.Id,
                "Ivan",
                "Ivanon",
                "test@test.com",
                "0888123456",
                DateTime.Today.AddDays(5),
                DateTime.Today
                );

            Assert.False(result.Success);
            Assert.Equal("End date must be after the start date!", result.ErrorMessage);
            Assert.Empty(dbContext.Reservations);
        }
        [Fact]
        public void CreateReservation_ShouldReturnFalseWhenDatesConflict()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            var car = new Car
            {
                Brand = "BMW",
                Model = "330d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/bmw.jpg"
            };
            dbContext.Cars.Add(car);
            dbContext.SaveChanges();

            var customer = new Customer
            {
                FirstName = "Ivan",
                LastName = "Ivanov",
                Email = "ivan@test.com",
                PhoneNumber = "0888123456"
            };

            var reservation = new Reservation
            {
                CarId = car.Id,
                Customer = customer,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                TotalPrice = 500,
                Status = AutoRentManager.Data.Enums.ReservationStatus.ReservationStatuses.Confirmed

            };
            dbContext.Reservations.Add(reservation);
            dbContext.SaveChanges();

            var reservationServicess = new ReservationService(dbContext);

            var result = reservationServicess.CreateReservation(
                car.Id,
                "Petar",
                "Petrov",
                "petar@gmail.com",
                "0893245678",
                DateTime.Today.AddDays(2),
                DateTime.Today.AddDays(7));

            Assert.False(result.Success);
            Assert.Equal("The selected dates conflict with an existing reservation.", result.ErrorMessage);
            Assert.Single(dbContext.Reservations);
        }
        [Fact]
        public void CreateReservation_ShouldCreateReservationSuccessfully()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new ApplicationDbContext(options);

            var car = new Car
            {
                Brand = "BMW",
                Model = "330d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/bmw.jpg"
            };
            dbContext.Cars.Add(car);
            dbContext.SaveChanges();

            var reservationService = new ReservationService(dbContext);
            var startDate = DateTime.Today;
            var endDate = DateTime.Today.AddDays(5);

            var result = reservationService.CreateReservation(
                 car.Id,
                "Petar",
                "Petrov",
                "petar@gmail.com",
                "0893245678",
                startDate,
                endDate);

            var reservation = dbContext.Reservations.FirstOrDefault();

            Assert.True(result.Success);
            Assert.Null(result.ErrorMessage);
            Assert.NotNull(reservation);
            Assert.Equal(100, car.PricePerDay);
            Assert.Equal(500, reservation.TotalPrice);
            Assert.Equal(car.Id, reservation.CarId);
            Assert.Equal(AutoRentManager.Data.Enums.ReservationStatus.ReservationStatuses.Pending, reservation.Status);

        }
        [Fact]
        public void CreateReservation_ShouldReuseExistingCustomer()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var dbContext = new ApplicationDbContext(options);

            var car = new Car
            {
                Brand = "BMW",
                Model = "330d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/bmw.jpg"
            };

            var customer = new Customer
            {
                FirstName = "Ivan",
                LastName = "Ivanov",
                Email = "ivan@gmail.com",
                PhoneNumber = "0888123456",

            };
            dbContext.Cars.Add(car);
            dbContext.Customers.Add(customer);
            dbContext.SaveChanges();

            var reservationService = new ReservationService(dbContext);

            var result = reservationService.CreateReservation(
                car.Id,
                "Ivan",
                "Ivanov",
                "ivan@gmail.com",
                "0888123456",
                DateTime.Today,
                DateTime.Today.AddDays(5));

            Assert.True(result.Success);
            Assert.Equal(1, dbContext.Customers.Count());
            Assert.Equal(1, dbContext.Reservations.Count());

            var reservation = dbContext.Reservations.FirstOrDefault();

            Assert.Equal(customer.Id, reservation.CustomerId);
        }
        [Fact]
        public void Confirm_ShouldReturnTrueWhenReservationExists()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
              .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
              .Options;
            using var dbContext = new ApplicationDbContext(options);

            var car = new Car
            {
                Brand = "BMW",
                Model = "330d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/bmw.jpg"
            };
            dbContext.Cars.Add(car);
            dbContext.SaveChanges();

            var reservation = new Reservation
            {
                CarId = car.Id,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                TotalPrice = 500,
                Status = AutoRentManager.Data.Enums.ReservationStatus.ReservationStatuses.Pending
            };
            dbContext.Reservations.Add(reservation);
            dbContext.SaveChanges();

            var reservationService = new ReservationService(dbContext);

            var result = reservationService.Confirm(reservation.Id);
            Assert.True(result);
            Assert.Equal(AutoRentManager.Data.Enums.ReservationStatus.ReservationStatuses.Confirmed,
                dbContext.Reservations.Find(reservation.Id).Status);
        }

        [Fact]
        public void Confirm_ShouldReturnFalseWhenReservationDoesNotExist()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
              .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
              .Options;
            using var dbContext = new ApplicationDbContext(options);
            var reservationService = new ReservationService(dbContext);
            var result = reservationService.Confirm(999);
            Assert.False(result);
            Assert.Empty(dbContext.Reservations);
        }

        [Fact]
        public void Cancel_ShouldReturnTrueWhenReservationExists()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
              .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
              .Options;

            using var dbContext = new ApplicationDbContext(options);

            var car = new Car
            {
                Brand = "BMW",
                Model = "330d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/bmw.jpg"
            };

            dbContext.Cars.Add(car);
            dbContext.SaveChanges();

            var reservation = new Reservation
            {
                CarId = car.Id,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                TotalPrice = 500,
                Status = AutoRentManager.Data.Enums.ReservationStatus.ReservationStatuses.Pending
            };

            dbContext.Reservations.Add(reservation);
            dbContext.SaveChanges();

            var reservationService = new ReservationService(dbContext);
            var result = reservationService.Cancel(reservation.Id);

            Assert.True(result);
            Assert.Equal(AutoRentManager.Data.Enums.ReservationStatus.ReservationStatuses.Cancelled,
                dbContext.Reservations.Find(reservation.Id).Status);
        }

        [Fact]
        public void Cancel_ShouldReturnFalseWhenReservationDoesNotExist()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
              .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
              .Options;
            using var dbContext = new ApplicationDbContext(options);
            var reservationService = new ReservationService(dbContext);
            var result = reservationService.Cancel(999);
            Assert.False(result);
            Assert.Empty(dbContext.Reservations);
        }

        [Fact]
        public void GetAll_ShouldReturnAllReservations()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
              .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
              .Options;

            using var dbContext = new ApplicationDbContext(options);

            var car = new Car
            {
                Brand = "BMW",
                Model = "330d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/bmw.jpg"
            };
            var customer = new Customer
            {
                FirstName = "Ivan",
                LastName = "Ivanov",
                Email = "ivan.ivanov@example.com",
                PhoneNumber = "0888123456"
            };

            dbContext.Cars.Add(car);
            dbContext.Customers.Add(customer);
            dbContext.SaveChanges();

            dbContext.Reservations.Add(new Reservation
            {
                CarId = car.Id,
                CustomerId = customer.Id,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                TotalPrice = 500,
                Status = AutoRentManager.Data.Enums.ReservationStatus.ReservationStatuses.Pending
            });
            dbContext.SaveChanges();

            var reservationService = new ReservationService(dbContext);
            var result = reservationService.GetAll();

            Assert.Single(result);
            Assert.NotNull(result[0].Car);
            Assert.NotNull(result[0].Customer);
        }

        [Fact]
        public void GetAll_ShouldReturnEmptyListWhenNoReservationsExist()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
              .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
              .Options;
            using var dbContext = new ApplicationDbContext(options);
            var reservationService = new ReservationService(dbContext);
            var result = reservationService.GetAll();
            Assert.Empty(result);
            Assert.Empty(dbContext.Reservations);
        }

        [Fact]
        public void GetCarById_ShouldReturnCarWhenItExists()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
              .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
              .Options;
            using var dbContext = new ApplicationDbContext(options);
            var reservationService = new ReservationService(dbContext);
            var car = new Car
            {
                Brand = "BMW",
                Model = "330d",
                Year = 2020,
                RegistrationNumber = "CA1234AB",
                PricePerDay = 100,
                ImageUrl = "https://example.com/bmw.jpg"
            };
            dbContext.Cars.Add(car);
            dbContext.SaveChanges();
            var result = reservationService.GetCarById(car.Id);

            Assert.NotNull(result);
            Assert.Equal("BMW", result.Brand);
            Assert.Equal("330d", result.Model);
            Assert.Equal(car.Id, result.Id);
        }

        [Fact]
        public void GetCarById_ShouldReturnNullWhenCarDoesNotExist()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
              .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
              .Options;
            using var dbContext = new ApplicationDbContext(options);
            var reservationService = new ReservationService(dbContext);
            var result = reservationService.GetCarById(999);

            Assert.Null(result);
        }
    }
}
