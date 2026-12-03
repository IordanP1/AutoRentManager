using AutoRentManager.Data.Models;

namespace AutoRentManager.Services.Interfaces
{
    internal interface IPaymentService
    {
        bool CreatePayment(int reservationId, decimal amount, string method, string status);

        List<Payment> GetPaymentsByReservationId(int reservationId);
    }
}
