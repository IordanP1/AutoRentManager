using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoRentManager.Services.Interfaces;
using System.Security.Claims;


namespace AutoRentManager.Controllers
{
    [Authorize]
    public class PaymentsController:Controller
    {
        private readonly IPaymentService paymentSevice;
        public PaymentsController(IPaymentService paymentService)
        {
            paymentSevice = paymentService;
        }
        public IActionResult Index(int reservationId)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrEmpty(email))
            {
                return Forbid();
            }

            var payments = paymentSevice.GetPaymentsByReservationId(reservationId, email);
            ViewBag.ReservationId = reservationId;
            return View(payments);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int reservationId, string paymentMethod)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrEmpty(email))
            {
                return Forbid();
            }

            var result = paymentSevice.CreatePayment(
                reservationId,
                paymentMethod,
                email);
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
