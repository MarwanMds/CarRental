using CarRental.Models;

namespace CarRental.Helpers
{
    // Calculations used by both the Dashboard and the Finance page
    public static class FinanceHelper
    {
        public static readonly string[] Colors =
        {
            "#2563eb", "#10b981", "#f59e0b", "#8b5cf6", "#ef4444", "#06b6d4", "#64748b"
        };

        // (part / total) in percent, without dividing by zero
        public static int Percent(decimal part, decimal total)
        {
            if (total <= 0) return 0;
            return (int)Math.Round(part / total * 100);
        }

        // Revenue and expenses of one month
        public static MonthStat GetMonth(List<Payment> payments, List<Expense> expenses, List<Rental> rentals, int year, int month)
        {
            var stat = new MonthStat();
            stat.Year = year;
            stat.Month = month;
            stat.Label = new DateTime(year, month, 1).ToString("MMM", new System.Globalization.CultureInfo("fr-FR"));
            stat.Revenue = payments.Where(p => p.PaymentDate.Year == year && p.PaymentDate.Month == month).Sum(p => p.Amount);
            stat.Expenses = expenses.Where(e => e.ExpenseDate.Year == year && e.ExpenseDate.Month == month).Sum(e => e.Amount);
            stat.RentalsStarted = rentals.Count(r => r.Status != "Cancelled" && r.StartDate.Year == year && r.StartDate.Month == month);
            return stat;
        }

        // Transforms "label -> amount" into a list with percentages and colors
        public static List<ChartItem> MakeChartItems(Dictionary<string, decimal> totals)
        {
            decimal sum = totals.Values.Sum();
            var list = new List<ChartItem>();
            int i = 0;

            foreach (var pair in totals.OrderByDescending(p => p.Value))
            {
                var item = new ChartItem();
                item.Label = pair.Key;
                item.Amount = pair.Value;
                item.Percent = Percent(pair.Value, sum);
                item.Color = Colors[i % Colors.Length];
                list.Add(item);
                i++;
            }
            return list;
        }

        // Revenue / expenses / profit of every car
        public static List<CarStat> GetCarStats(List<Car> cars, List<Rental> rentals, List<Payment> payments, List<Expense> expenses)
        {
            var list = new List<CarStat>();

            foreach (var car in cars)
            {
                var carRentals = rentals.Where(r => r.CarId == car.CarId && r.Status != "Cancelled").ToList();
                var rentalIds = carRentals.Select(r => r.RentalId).ToList();

                var stat = new CarStat();
                stat.Car = car;
                stat.Revenue = payments.Where(p => rentalIds.Contains(p.RentalId)).Sum(p => p.Amount);
                stat.Expenses = expenses.Where(e => e.CarId == car.CarId).Sum(e => e.Amount);
                stat.RentalCount = carRentals.Count;
                stat.DaysRented = carRentals.Sum(r => r.Days);
                list.Add(stat);
            }
            return list;
        }

        // Text for the CSS "conic-gradient" used by the donut charts
        public static string DonutStyle(List<ChartItem> items)
        {
            decimal total = items.Sum(i => i.Amount);
            if (total <= 0) return "background: #e5e7eb;";

            var parts = new List<string>();
            decimal start = 0;
            foreach (var item in items)
            {
                decimal end = start + item.Amount / total * 100;
                parts.Add(item.Color + " " + start.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
                          + "% " + end.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "%");
                start = end;
            }
            return "background: conic-gradient(" + string.Join(", ", parts) + ");";
        }
    }
}
