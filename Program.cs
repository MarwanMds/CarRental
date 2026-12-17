using System.Globalization;
using CarRental.Data;
using Microsoft.EntityFrameworkCore;

// Numbers use a dot (250.50) so the forms and the validation work the same everywhere
var culture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<CarRentalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CarRentalDb")));

var app = builder.Build();

// Creates the new "Expenses" table if the database does not have it yet.
// (The same script is in Database/expenses_table.sql)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CarRentalContext>();
    db.Database.ExecuteSqlRaw(@"
        IF OBJECT_ID('dbo.Expenses', 'U') IS NULL
        CREATE TABLE dbo.Expenses (
            ExpenseID   INT IDENTITY(1,1) PRIMARY KEY,
            CarID       INT NULL,
            Category    NVARCHAR(30) NOT NULL,
            Description NVARCHAR(200) NULL,
            Amount      DECIMAL(10,2) NOT NULL,
            ExpenseDate DATE NOT NULL DEFAULT (CONVERT(date, GETDATE())),
            CONSTRAINT FK_Expenses_Cars FOREIGN KEY (CarID) REFERENCES dbo.Cars(CarID) ON DELETE SET NULL
        )");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
