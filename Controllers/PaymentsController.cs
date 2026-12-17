using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CarRental.Data;
using CarRental.Models;

namespace CarRental.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly CarRentalContext _context;

        public PaymentsController(CarRentalContext context)
        {
            _context = context;
        }

        // GET: Payments
        public async Task<IActionResult> Index(string? methodFilter)
        {
            var query = _context.Payments
                .Include(p => p.Rental).ThenInclude(r => r.Client)
                .Include(p => p.Rental).ThenInclude(r => r.Car)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(methodFilter) && methodFilter != "All")
            {
                query = query.Where(p => p.PaymentMethod == methodFilter);
            }

            var payments = await query.OrderByDescending(p => p.PaymentDate).ThenByDescending(p => p.PaymentId).ToListAsync();

            ViewBag.MethodFilter = methodFilter ?? "All";
            ViewBag.Total = payments.Sum(p => p.Amount);
            return View(payments);
        }

        // GET: Payments/Create
        public async Task<IActionResult> Create(int? rentalId)
        {
            await FillRentalsDropDown(rentalId);

            var payment = new Payment();
            payment.RentalId = rentalId ?? 0;
            payment.PaymentDate = DateOnly.FromDateTime(DateTime.Today);
            return View(payment);
        }

        // POST: Payments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RentalId,Amount,PaymentDate,PaymentMethod")] Payment payment)
        {
            if (payment.Amount <= 0)
            {
                ModelState.AddModelError("Amount", "Le montant doit être supérieur à zéro.");
            }

            var rental = await _context.Rentals
                .Include(r => r.Payments)
                .FirstOrDefaultAsync(r => r.RentalId == payment.RentalId);

            if (rental == null || rental.Status == "Cancelled")
            {
                ModelState.AddModelError("RentalId", "Location invalide ou annulée.");
            }
            else if (rental.RemainingAmount <= 0)
            {
                ModelState.AddModelError("Amount", "Cette location est déjà payée en entier.");
            }
            else if (payment.Amount > rental.RemainingAmount)
            {
                ModelState.AddModelError("Amount", "Le montant dépasse le reste à payer (" + rental.RemainingAmount.ToString("N2") + " MAD).");
            }

            if (!ModelState.IsValid)
            {
                await FillRentalsDropDown(payment.RentalId);
                return View(payment);
            }

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Paiement de " + payment.Amount.ToString("N2") + " MAD enregistré.";
            return RedirectToAction(nameof(Index));
        }

        // ---------- private methods ----------

        private async Task FillRentalsDropDown(int? selectedRentalId)
        {
            var rentals = await _context.Rentals
                .Include(r => r.Client)
                .Include(r => r.Car)
                .Include(r => r.Payments)
                .Where(r => r.Status != "Cancelled")
                .OrderByDescending(r => r.RentalId)
                .ToListAsync();

            var items = new List<object>();
            var summary = new Dictionary<string, object>();

            foreach (var r in rentals)
            {
                string text = "#" + r.RentalId + " - " + r.Client.FullName + " (" + r.Car.Brand + " " + r.Car.Model + ") | Reste : " + r.RemainingAmount.ToString("N2") + " MAD";
                items.Add(new { r.RentalId, Text = text });
                summary[r.RentalId.ToString()] = new { total = r.TotalPrice, paid = r.PaidAmount, remaining = r.RemainingAmount };
            }

            ViewData["RentalId"] = new SelectList(items, "RentalId", "Text", selectedRentalId);
            ViewBag.SummaryJson = JsonSerializer.Serialize(summary);
        }
    }
}
