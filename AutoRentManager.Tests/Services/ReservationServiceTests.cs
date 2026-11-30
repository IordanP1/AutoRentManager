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
    }
}
