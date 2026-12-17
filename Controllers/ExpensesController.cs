using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CarRental.Data;
using CarRental.Models;

namespace CarRental.Controllers
{
    // Expenses of the agency (maintenance, fuel, insurance...)
    public class ExpensesController : Controller
    {
        private readonly CarRentalContext _context;

        public ExpensesController(CarRentalContext context)
        {
            _context = context;
        }

        // GET: Expenses
        public async Task<IActionResult> Index(string? category, int? carId)
        {
            var query = _context.Expenses.Include(e => e.Car).AsQueryable();

            if (!string.IsNullOrWhiteSpace(category) && category != "All")
            {
                query = query.Where(e => e.Category == category);
            }
            if (carId != null)
            {
                query = query.Where(e => e.CarId == carId);
            }

            var expenses = await query.OrderByDescending(e => e.ExpenseDate).ThenByDescending(e => e.ExpenseId).ToListAsync();

            var today = DateOnly.FromDateTime(DateTime.Today);
            ViewBag.Total = expenses.Sum(e => e.Amount);
            ViewBag.ThisMonth = expenses.Where(e => e.ExpenseDate.Year == today.Year && e.ExpenseDate.Month == today.Month).Sum(e => e.Amount);
            ViewBag.Category = category ?? "All";
            ViewBag.CarId = carId;
            ViewBag.Cars = await _context.Cars.OrderBy(c => c.Brand).ToListAsync();
            return View(expenses);
        }

        // GET: Expenses/Create
        public async Task<IActionResult> Create(int? carId)
        {
            await FillCarsDropDown(carId);

            var expense = new Expense();
            expense.CarId = carId;
            expense.ExpenseDate = DateOnly.FromDateTime(DateTime.Today);
            return View(expense);
        }

        // POST: Expenses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CarId,Category,Description,Amount,ExpenseDate")] Expense expense)
        {
            if (!ModelState.IsValid)
            {
                await FillCarsDropDown(expense.CarId);
                return View(expense);
            }

            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Dépense de " + expense.Amount.ToString("N2") + " MAD enregistrée.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Expenses/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense != null)
            {
                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Dépense supprimée.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task FillCarsDropDown(int? selectedCarId)
        {
            var cars = await _context.Cars.OrderBy(c => c.Brand).ToListAsync();
            var items = cars.Select(c => new { c.CarId, Text = c.Brand + " " + c.Model + " (" + c.RegistrationNumber + ")" }).ToList();
            ViewData["CarId"] = new SelectList(items, "CarId", "Text", selectedCarId);
        }
    }
}
