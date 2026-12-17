using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRental.Data;
using CarRental.Helpers;
using CarRental.Models;

namespace CarRental.Controllers
{
    public class HomeController : Controller
    {
        private readonly CarRentalContext _context;

        public HomeController(CarRentalContext context)
        {
            _context = context;
        }

        // Dashboard
        public async Task<IActionResult> Index()
        {
            // Load the data once, then do the calculations in memory
            var cars = await _context.Cars.ToListAsync();
            var rentals = await _context.Rentals
                .Include(r => r.Client)
                .Include(r => r.Car)
                .Include(r => r.Payments)
                .ToListAsync();
            var payments = await _context.Payments.ToListAsync();
            var expenses = await _context.Expenses.ToListAsync();

            var today = DateOnly.FromDateTime(DateTime.Today);
            var validRentals = rentals.Where(r => r.Status != "Cancelled").ToList();

            var vm = new DashboardViewModel();

            // ----- Fleet -----
            vm.TotalCars = cars.Count;
            vm.AvailableCars = cars.Count(c => c.Status == "Available");
            vm.RentedCars = cars.Count(c => c.Status == "Rented");
            vm.MaintenanceCars = cars.Count(c => c.Status == "Maintenance");
            vm.OccupancyRate = FinanceHelper.Percent(vm.RentedCars, vm.TotalCars);
            vm.TotalClients = await _context.Clients.CountAsync();
            vm.TotalRentals = validRentals.Count;
            vm.ActiveRentals = rentals.Count(r => r.Status == "Active");

            vm.FleetStatus.Add(new ChartItem { Label = "Disponibles", Amount = vm.AvailableCars, Color = "#10b981" });
            vm.FleetStatus.Add(new ChartItem { Label = "Loués", Amount = vm.RentedCars, Color = "#2563eb" });
            vm.FleetStatus.Add(new ChartItem { Label = "Maintenance", Amount = vm.MaintenanceCars, Color = "#f59e0b" });

            // ----- Money -----
            vm.CollectedRevenue = payments.Sum(p => p.Amount);
            vm.ExpectedRevenue = validRentals.Sum(r => r.TotalPrice);
            vm.PendingBalance = validRentals.Sum(r => r.RemainingAmount);
            vm.CollectionRate = FinanceHelper.Percent(vm.ExpectedRevenue - vm.PendingBalance, vm.ExpectedRevenue);
            vm.TotalExpenses = expenses.Sum(e => e.Amount);
            vm.NetProfit = vm.CollectedRevenue - vm.TotalExpenses;
            vm.ProfitMargin = FinanceHelper.Percent(vm.NetProfit, vm.CollectedRevenue);

            if (validRentals.Count > 0)
            {
                vm.AverageRentalValue = validRentals.Average(r => r.TotalPrice);
                vm.AverageRentalDays = Math.Round(validRentals.Average(r => r.Days), 1);
            }

            // ----- Last 6 months (revenue / expenses) -----
            for (int i = 5; i >= 0; i--)
            {
                var date = DateTime.Today.AddMonths(-i);
                vm.Months.Add(FinanceHelper.GetMonth(payments, expenses, rentals, date.Year, date.Month));
            }

            var thisMonth = vm.Months[5];
            var lastMonth = vm.Months[4];
            vm.ThisMonthRevenue = thisMonth.Revenue;
            vm.ThisMonthExpenses = thisMonth.Expenses;
            vm.LastMonthRevenue = lastMonth.Revenue;
            if (lastMonth.Revenue > 0)
            {
                vm.RevenueGrowth = (int)Math.Round((thisMonth.Revenue - lastMonth.Revenue) / lastMonth.Revenue * 100);
            }

            // ----- Charts: payment methods and expenses of the year -----
            var byMethod = payments
                .GroupBy(p => p.PaymentMethod)
                .ToDictionary(g => UiHelper.StatusLabel(g.Key), g => g.Sum(p => p.Amount));
            vm.PaymentMethods = FinanceHelper.MakeChartItems(byMethod);

            var byCategory = expenses
                .Where(e => e.ExpenseDate.Year == today.Year)
                .GroupBy(e => e.Category)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
            vm.ExpenseCategories = FinanceHelper.MakeChartItems(byCategory);

            // ----- Best cars -----
            vm.TopCars = FinanceHelper.GetCarStats(cars, rentals, payments, expenses)
                .Where(c => c.Revenue > 0)
                .OrderByDescending(c => c.Revenue)
                .Take(5)
                .ToList();

            // ----- Lists -----
            vm.PendingRentals = validRentals
                .Where(r => r.RemainingAmount > 0)
                .OrderByDescending(r => r.RemainingAmount)
                .Take(5)
                .ToList();

            vm.LateRentals = rentals.Where(r => r.IsLate).OrderBy(r => r.EndDate).ToList();

            vm.ReturnsSoon = rentals
                .Where(r => r.Status == "Active" && r.EndDate >= today && r.EndDate <= today.AddDays(3))
                .OrderBy(r => r.EndDate)
                .ToList();

            vm.RecentRentals = rentals.OrderByDescending(r => r.RentalId).Take(6).ToList();

            return View(vm);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
