using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoRentManager.Services.Interfaces;


namespace AutoRentManager.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PaymentsController:Controller
    {
        private readonly IPaymentService paymentSrvice;
        public PaymentsController(IPaymentService paymentService)
        {
            paymentSrvice = paymentService;
        }
        public IActionResult Index(int reservationId)
        {
            var payments = paymentSrvice.GetPaymentsByReservationId(reservationId);
            ViewBag.ReservationId = reservationId;
            return View(payments);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int reservationId, string paymentMethod, decimal amount)
        {
            var result = paymentSrvice.CreatePayment(
                reservationId,
                amount,
                paymentMethod);
            if (!result)
            {
                TempData["Error"] = "Payment could not be created.";
                return RedirectToAction("Index", new { reservationId });
            }

            TempData["Success"] = "Payment created successfully.";

            return RedirectToAction("Index", new { reservationId });
        }
    }
}
