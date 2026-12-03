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

            var customer = new Customer
            {
                FirstName = "Ivan",
                LastName = "Ivanov",
                Email = "test@example.com",
                PhoneNumber = "0888123456"
            };
            var reservation = new Reservation
            {
                Customer = customer,
                CarId = customer.Id,
                CustomerId = 1,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                TotalPrice = 500,
                Status = Data.Enums.ReservationStatus.ReservationStatuses.Pending
            };

            context.Reservations.Add(reservation);
            context.SaveChanges();

            var service = new PaymentService(context);

            var restult = service.CreatePayment(reservation.Id, "Card", customer.Email);
            Assert.True(restult);
            Assert.Single(context.Payments);
        }
        [Fact]
        public void CreatePayment_ShouldReturnFalseWhenReservationDoesNotExist()
        {
            using var context = CreateContext();
            var service = new PaymentService(context);

            var result = service.CreatePayment(999, "Credit Card", "test@example.com");
            Assert.False(result);
            Assert.Empty(context.Payments);
        }

        [Fact]
        public void CreatePayment_ShouldReturnFalseWhenPaymentMethodIsEmpty()
        {
            using var context = CreateContext();
            var customer = new Customer
            {
                FirstName = "Ivan",
                LastName = "Ivanov",
                Email = "test@example.com",
                PhoneNumber = "0888123456"
            };
            var reservation = new Reservation
            {

                CarId = 1,
                CustomerId = 1,
                Customer = customer,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                TotalPrice = 500,
                Status = Data.Enums.ReservationStatus.ReservationStatuses.Pending
            };

            context.Reservations.Add(reservation);
            context.SaveChanges();

            var service = new PaymentService(context);
            var result = service.CreatePayment(reservation.Id, "",customer.Email);

            Assert.False(result);
            Assert.Empty(context.Payments);
        }

        [Fact]
        public void CreatePayment_ShouldSetPendingStatusForCashPayment()
        {
            using var context = CreateContext();
            var customer = new Customer
            {
                FirstName = "Ivan",
                LastName = "Ivanov",
                Email = "test@example.com",
                PhoneNumber = "0888123456"
            };
            var reservation = new Reservation
            {
                CarId = 1,
                CustomerId = 1,
                Customer = customer,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                TotalPrice = 500,
                Status = Data.Enums.ReservationStatus.ReservationStatuses.Pending
            };
            context.Reservations.Add(reservation);
            context.SaveChanges();

            var service = new PaymentService(context);

            var result = service.CreatePayment(reservation.Id, "Cash", customer.Email);

            Assert.True(result);
            Assert.Single(context.Payments);
            Assert.Equal(PaymentStatus.Pending, context.Payments.First().Status);
            Assert.Equal("Cash", context.Payments.First().PaymentMethod);
            Assert.Equal(500, context.Payments.First().Amount);
        }
        [Fact]
        public void GetPaymentsByReservationId_ShouldReturnPaymentsForGivenReservation()
        {
            using var context = CreateContext();

            var customer = new Customer
            {
                FirstName = "Ivan",
                LastName = "Ivanov",
                Email = "test@example.com",
                PhoneNumber = "0888123456"
            };

            var reservation = new Reservation
            {
                CarId = 1,
                CustomerId = 1,
                Customer = customer,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                TotalPrice = 500,
                Status = Data.Enums.ReservationStatus.ReservationStatuses.Pending
            };
            context.Reservations.Add(reservation);
            context.SaveChanges();

            context.Payments.Add(new Payment
            {
                ReservationId = reservation.Id,
                Reservation = reservation,
                Amount = 500,
                PaymentMethod = "Card",
                Status = PaymentStatus.Completed
            });
            context.SaveChanges();

            var service = new PaymentService(context);
            var result = service.GetPaymentsByReservationId(1, customer.Email);

            Assert.Single(result);
            Assert.Equal(500, result[0].Amount);
        }
    }
}
