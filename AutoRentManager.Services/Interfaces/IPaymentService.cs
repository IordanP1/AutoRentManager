using AutoRentManager.Data.Models;

namespace AutoRentManager.Services.Interfaces
{
    public interface IPaymentService
    {
        bool CreatePayment(int reservationId, decimal amount, string method);

        List<Payment> GetPaymentsByReservationId(int reservationId);
    }
}
