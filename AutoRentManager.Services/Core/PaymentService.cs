using AutoRentManager.Data.Data;
using AutoRentManager.Data.Models;
using AutoRentManager.Data.Enums;
using AutoRentManager.Services.Interfaces;

namespace AutoRentManager.Services.Core
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext dbContext;
        public PaymentService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public bool CreatePayment(int reservationId, string paymentMethod,string userEmail)
        {
            var reservation = dbContext.Reservations
                .FirstOrDefault(r => r.Id == reservationId &&
                r.Customer.Email == userEmail);

            if (reservation == null || string.IsNullOrWhiteSpace(paymentMethod))
            {
                return false;
            }

            var payment = new Payment
            {
                ReservationId = reservationId,
                Amount = reservation.TotalPrice,
                PaymentMethod = paymentMethod,
                PaymentDate = DateTime.UtcNow,
                Status = paymentMethod == "Card"
                    ? PaymentStatus.Completed
                    : PaymentStatus.Pending
            };

            dbContext.Payments.Add(payment);
            dbContext.SaveChanges();

            return true;
        }
        public List<Payment> GetPaymentsByReservationId(int reservationId,string userEmail)
        {
            return dbContext.Payments
                .Where(p=>p.ReservationId == reservationId
                && p.Reservation !=null
                && p.Reservation.Customer !=null
                && p.Reservation.Customer.Email == userEmail)
                .ToList();
        }
    }
}
