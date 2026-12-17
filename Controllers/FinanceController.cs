using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRental.Data;
using CarRental.Helpers;
using CarRental.Models;

namespace CarRental.Controllers
{
    // Financial report of one year: revenue, expenses, profit
    public class FinanceController : Controller
    {
        private readonly CarRentalContext _context;

        public FinanceController(CarRentalContext context)
        {
            _context = context;
        }

        // GET: Finance?year=2026
        public async Task<IActionResult> Index(int? year)
        {
            var vm = await BuildReport(year ?? DateTime.Today.Year);
            return View(vm);
        }

        // GET: Finance/ExportCsv?year=2026  (opens in Excel)
        public async Task<IActionResult> ExportCsv(int? year)
        {
            var vm = await BuildReport(year ?? DateTime.Today.Year);

            var csv = new StringBuilder();
            csv.AppendLine("Mois;Revenus;Depenses;Benefice;Nouvelles locations");
            foreach (var m in vm.Months)
            {
                csv.AppendLine(m.Label + ";" + m.Revenue + ";" + m.Expenses + ";" + m.Profit + ";" + m.RentalsStarted);
            }
            csv.AppendLine("Total;" + vm.Revenue + ";" + vm.Expenses + ";" + vm.Profit + ";" + vm.RentalCount);

            // the first character helps Excel to read the accents
            byte[] bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
            return File(bytes, "text/csv", "rapport-financier-" + vm.Year + ".csv");
        }

        private async Task<FinanceViewModel> BuildReport(int year)
        {
            var cars = await _context.Cars.ToListAsync();
            var rentals = await _context.Rentals.Include(r => r.Payments).ToListAsync();
            var allPayments = await _context.Payments.ToListAsync();
            var allExpenses = await _context.Expenses.ToListAsync();

            // only the data of the chosen year
            var payments = allPayments.Where(p => p.PaymentDate.Year == year).ToList();
            var expenses = allExpenses.Where(e => e.ExpenseDate.Year == year).ToList();

            var vm = new FinanceViewModel();
            vm.Year = year;

            // list of years for the drop-down list
            int firstYear = DateTime.Today.Year;
            if (allPayments.Count > 0) firstYear = Math.Min(firstYear, allPayments.Min(p => p.PaymentDate.Year));
            if (allExpenses.Count > 0) firstYear = Math.Min(firstYear, allExpenses.Min(e => e.ExpenseDate.Year));
            for (int y = DateTime.Today.Year; y >= firstYear; y--)
            {
                vm.Years.Add(y);
            }
            if (!vm.Years.Contains(year)) vm.Years.Add(year);

            // 12 months
            for (int month = 1; month <= 12; month++)
            {
                vm.Months.Add(FinanceHelper.GetMonth(payments, expenses, rentals, year, month));
            }

            vm.Revenue = payments.Sum(p => p.Amount);
            vm.Expenses = expenses.Sum(e => e.Amount);
            vm.Margin = FinanceHelper.Percent(vm.Profit, vm.Revenue);
            vm.RentalCount = vm.Months.Sum(m => m.RentalsStarted);

            vm.Cars = FinanceHelper.GetCarStats(cars, rentals, payments, expenses)
                .OrderByDescending(c => c.Profit)
                .ToList();

            var byCategory = expenses.GroupBy(e => e.Category).ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
            vm.ExpenseCategories = FinanceHelper.MakeChartItems(byCategory);

            var byMethod = payments.GroupBy(p => p.PaymentMethod).ToDictionary(g => UiHelper.StatusLabel(g.Key), g => g.Sum(p => p.Amount));
            vm.PaymentMethods = FinanceHelper.MakeChartItems(byMethod);

            return vm;
        }
    }
}
