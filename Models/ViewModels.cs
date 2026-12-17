namespace CarRental.Models
{
    // One bar / one slice of a chart
    public class ChartItem
    {
        public string Label { get; set; } = "";
        public decimal Amount { get; set; }
        public int Percent { get; set; }
        public string Color { get; set; } = "#2563eb";
    }

    // Revenue, expenses and profit of one month
    public class MonthStat
    {
        public string Label { get; set; } = "";
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Revenue { get; set; }
        public decimal Expenses { get; set; }
        public decimal Profit { get { return Revenue - Expenses; } }
        public int RentalsStarted { get; set; }
    }

    // Money made by one car
    public class CarStat
    {
        public Car Car { get; set; } = null!;
        public decimal Revenue { get; set; }
        public decimal Expenses { get; set; }
        public decimal Profit { get { return Revenue - Expenses; } }
        public int RentalCount { get; set; }
        public int DaysRented { get; set; }
    }

    public class DashboardViewModel
    {
        // Fleet
        public int TotalCars { get; set; }
        public int AvailableCars { get; set; }
        public int RentedCars { get; set; }
        public int MaintenanceCars { get; set; }
        public int OccupancyRate { get; set; }
        public int TotalClients { get; set; }
        public int ActiveRentals { get; set; }
        public int TotalRentals { get; set; }

        // Money
        public decimal CollectedRevenue { get; set; }
        public decimal ExpectedRevenue { get; set; }
        public decimal PendingBalance { get; set; }
        public int CollectionRate { get; set; }
        public decimal ThisMonthRevenue { get; set; }
        public decimal LastMonthRevenue { get; set; }
        public int? RevenueGrowth { get; set; }      // null when last month = 0
        public decimal TotalExpenses { get; set; }
        public decimal ThisMonthExpenses { get; set; }
        public decimal NetProfit { get; set; }
        public int ProfitMargin { get; set; }
        public decimal AverageRentalValue { get; set; }
        public double AverageRentalDays { get; set; }

        // Lists for the charts and tables
        public List<MonthStat> Months { get; set; } = new List<MonthStat>();
        public List<ChartItem> FleetStatus { get; set; } = new List<ChartItem>();
        public List<ChartItem> PaymentMethods { get; set; } = new List<ChartItem>();
        public List<ChartItem> ExpenseCategories { get; set; } = new List<ChartItem>();
        public List<CarStat> TopCars { get; set; } = new List<CarStat>();
        public List<Rental> PendingRentals { get; set; } = new List<Rental>();
        public List<Rental> LateRentals { get; set; } = new List<Rental>();
        public List<Rental> ReturnsSoon { get; set; } = new List<Rental>();
        public List<Rental> RecentRentals { get; set; } = new List<Rental>();
    }

    public class FinanceViewModel
    {
        public int Year { get; set; }
        public List<int> Years { get; set; } = new List<int>();
        public decimal Revenue { get; set; }
        public decimal Expenses { get; set; }
        public decimal Profit { get { return Revenue - Expenses; } }
        public int Margin { get; set; }
        public int RentalCount { get; set; }
        public List<MonthStat> Months { get; set; } = new List<MonthStat>();
        public List<CarStat> Cars { get; set; } = new List<CarStat>();
        public List<ChartItem> ExpenseCategories { get; set; } = new List<ChartItem>();
        public List<ChartItem> PaymentMethods { get; set; } = new List<ChartItem>();
    }

    public class CarDetailsViewModel
    {
        public Car Car { get; set; } = null!;
        public List<Rental> Rentals { get; set; } = new List<Rental>();
        public List<Expense> Expenses { get; set; } = new List<Expense>();
        public decimal Revenue { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Profit { get { return Revenue - TotalExpenses; } }
    }

    public class PlanningViewModel
    {
        public DateOnly Start { get; set; }
        public int NumberOfDays { get; set; } = 30;
        public List<Car> Cars { get; set; } = new List<Car>();
        public List<Rental> Rentals { get; set; } = new List<Rental>();
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
    }
}
