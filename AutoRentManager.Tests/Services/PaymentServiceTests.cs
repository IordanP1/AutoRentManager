using AutoRentManager.Data.Data;
using AutoRentManager.Data.Models;
using AutoRentManager.Services.Core;
using Microsoft.EntityFrameworkCore;
using AutoRentManager.Data.Enums;

namespace AutoRentManager.Tests.Services
{
    public class PaymentServiceTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }
        [Fact]
        public void CreatePayment_ShouldReturnTrueWhenPaymentIsValid()
        {
            using var context = CreateContext();

            var reservation = new Reservation
            {
                CarId = 1,
                CustomerId = 1,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                TotalPrice = 500,
                Status = Data.Enums.ReservationStatus.ReservationStatuses.Pending
            };

            context.Reservations.Add(reservation);
            context.SaveChanges();

            var service = new PaymentService(context);

            var restult = service.CreatePayment(reservation.Id, 500, "Credit Card");
            Assert.True(restult);
            Assert.Single(context.Payments);
        }
        [Fact]
        public void CreatePayment_ShouldReturnFalseWhenReservationDoesNotExist()
        {
            using var context = CreateContext();
            var service = new PaymentService(context);

            var result = service.CreatePayment(999, 500, "Credit Card");
            Assert.False(result);
            Assert.Empty(context.Payments);
        }

        [Fact]
        public void CreatePayment_ShouldReturnFalseWhenPaymentMethodIsEmpty()
        {
            using var context = CreateContext();
            var reservation = new Reservation
            {
                CarId = 1,
                CustomerId = 1,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                TotalPrice = 500,
                Status = Data.Enums.ReservationStatus.ReservationStatuses.Pending
            };

            context.Reservations.Add(reservation);
            context.SaveChanges();

            var service = new PaymentService(context);
            var result = service.CreatePayment(reservation.Id, 500, "");

            Assert.False(result);
            Assert.Empty(context.Payments);
        }

        [Fact]
        public void CreatePayment_ShouldReturnFalseWhenAmountIsInvalid()
        {
            using var context = CreateContext();
            var reservation = new Reservation
            {
                CarId = 1,
                CustomerId = 1,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                TotalPrice = 500,
                Status = Data.Enums.ReservationStatus.ReservationStatuses.Pending
            };
            context.Reservations.Add(reservation);
            context.SaveChanges();

            var service = new PaymentService(context);

            var result = service.CreatePayment(reservation.Id, -100, "Credit Card");
            Assert.False(result);
            Assert.Empty(context.Payments);
        }
        [Fact]
        public void GetPaymentsByReservationId_ShouldReturnPaymentsForGivenReservation()
        {
            using var context = CreateContext();

            context.Payments.AddRange(
                new Payment
                {
                    ReservationId = 1,
                    Amount = 500,
                    PaymentMethod = "Credit Card",
                    Status = PaymentStatus.Completed,
                },
                new Payment
                {
                    ReservationId = 2,
                    Amount = 300,
                    PaymentMethod = "PayPal",
                    Status = PaymentStatus.Completed,
                }
            );
            context.SaveChanges();

            var service = new PaymentService(context);
            var result = service.GetPaymentsByReservationId(1);

            Assert.Single(result);
            Assert.Equal(500, result[0].Amount);
        }
    }
}
