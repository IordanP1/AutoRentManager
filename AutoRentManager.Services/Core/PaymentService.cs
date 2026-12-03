using AutoRentManager.Data.Data;
using AutoRentManager.Data.Models;
using AutoRentManager.Data.Enums;

namespace AutoRentManager.Services.Core
{
    public class PaymentService
    {
        private readonly ApplicationDbContext dbContext;
        public PaymentService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public bool CreatePayment(int reservationId, decimal amount, string method)
        {
            var reservation = dbContext.Reservations.Find(reservationId);

            if (reservation==null ||string.IsNullOrWhiteSpace(method)||amount <= 0)
            {
                return false;
            }
            var payment  = new Payment
            {
                ReservationId = reservationId,
                Amount = amount,
                PaymentMethod = method,
                PaymentDate = DateTime.UtcNow,
                Status = PaymentStatus.Completed
            };
            dbContext.Payments.Add(payment);
            dbContext.SaveChanges();
            return true;

        }
        public List<Payment> GetPaymentsByReservationId(int reservationId)
        {
            return dbContext.Payments
                .Where(p=>p.ReservationId == reservationId)
                .ToList();
        }
    }
}
