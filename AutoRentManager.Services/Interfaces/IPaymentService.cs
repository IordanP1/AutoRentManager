using AutoRentManager.Data.Models;

namespace AutoRentManager.Services.Interfaces
{
    public interface IPaymentService
    {
        bool CreatePayment(int reservationId, string paymentMethod,string userEmail);

        List<Payment> GetPaymentsByReservationId(int reservationId,string userEmail);
    }
}
