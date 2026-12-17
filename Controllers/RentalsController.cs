using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CarRental.Data;
using CarRental.Models;

namespace CarRental.Controllers
{
    public class RentalsController : Controller
    {
        private readonly CarRentalContext _context;

        public RentalsController(CarRentalContext context)
        {
            _context = context;
        }

        // GET: Rentals
        public async Task<IActionResult> Index(string? search, string? statusFilter)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var query = _context.Rentals
                .Include(r => r.Client)
                .Include(r => r.Car)
                .Include(r => r.Payments)
                .AsQueryable();

            if (statusFilter == "Late")
            {
                query = query.Where(r => r.Status == "Active" && r.EndDate < today);
            }
            else if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "All")
            {
                query = query.Where(r => r.Status == statusFilter);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(r => r.Client.FullName.Contains(search)
                                      || r.Car.Brand.Contains(search)
                                      || r.Car.Model.Contains(search)
                                      || r.Car.RegistrationNumber.Contains(search));
            }

            // numbers shown on the filter buttons
            ViewBag.CountAll = await _context.Rentals.CountAsync();
            ViewBag.CountActive = await _context.Rentals.CountAsync(r => r.Status == "Active");
            ViewBag.CountLate = await _context.Rentals.CountAsync(r => r.Status == "Active" && r.EndDate < today);
            ViewBag.CountCompleted = await _context.Rentals.CountAsync(r => r.Status == "Completed");
            ViewBag.CountCancelled = await _context.Rentals.CountAsync(r => r.Status == "Cancelled");

            ViewBag.Search = search;
            ViewBag.StatusFilter = statusFilter ?? "All";
            return View(await query.OrderByDescending(r => r.RentalId).ToListAsync());
        }

        // GET: Rentals/Details/5  (the receipt)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var rental = await _context.Rentals
                .Include(r => r.Client)
                .Include(r => r.Car)
                .Include(r => r.Payments)
                .FirstOrDefaultAsync(r => r.RentalId == id);

            if (rental == null) return NotFound();
            return View(rental);
        }

        // GET: Rentals/Planning  (calendar of the fleet)
        public async Task<IActionResult> Planning(string? start)
        {
            var vm = new PlanningViewModel();

            // the calendar starts 3 days before today (or at the chosen date)
            vm.Start = DateOnly.FromDateTime(DateTime.Today).AddDays(-3);
            if (DateOnly.TryParse(start, out DateOnly chosen))
            {
                vm.Start = chosen;
            }
            var end = vm.Start.AddDays(vm.NumberOfDays);

            vm.Cars = await _context.Cars.OrderBy(c => c.Brand).ThenBy(c => c.Model).ToListAsync();
            vm.Rentals = await _context.Rentals
                .Include(r => r.Client)
                .Where(r => r.Status != "Cancelled" && r.StartDate < end && r.EndDate >= vm.Start)
                .ToListAsync();

            return View(vm);
        }

        // GET: Rentals/Create
        public async Task<IActionResult> Create(int? carId, int? clientId)
        {
            await FillDropDowns(clientId, carId);

            var rental = new Rental();
            rental.CarId = carId ?? 0;
            rental.ClientId = clientId ?? 0;
            rental.StartDate = DateOnly.FromDateTime(DateTime.Today);
            rental.EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
            return View(rental);
        }

        // POST: Rentals/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClientId,CarId,StartDate,EndDate")] Rental rental)
        {
            if (rental.EndDate <= rental.StartDate)
            {
                ModelState.AddModelError("EndDate", "La date de fin doit être après la date de début.");
            }

            var car = await _context.Cars.FindAsync(rental.CarId);
            if (car == null || car.Status != "Available")
            {
                ModelState.AddModelError("CarId", "Ce véhicule n'est pas disponible.");
            }

            // another active rental on the same dates?
            bool overlap = await _context.Rentals.AnyAsync(r => r.CarId == rental.CarId
                                                             && r.Status == "Active"
                                                             && r.StartDate < rental.EndDate
                                                             && r.EndDate > rental.StartDate);
            if (overlap)
            {
                ModelState.AddModelError("", "Ce véhicule a déjà une location sur ces dates.");
            }

            if (!ModelState.IsValid || car == null)
            {
                await FillDropDowns(rental.ClientId, rental.CarId);
                return View(rental);
            }

            rental.TotalPrice = rental.Days * car.PricePerDay;
            rental.Status = "Active";
            car.Status = "Rented";

            // one SaveChanges saves the rental and the car together
            _context.Rentals.Add(rental);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Location créée : " + rental.TotalPrice.ToString("N2") + " MAD.";
            return RedirectToAction(nameof(Details), new { id = rental.RentalId });
        }

        // POST: Rentals/Complete/5  (the car comes back)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            var rental = await _context.Rentals.Include(r => r.Car).FirstOrDefaultAsync(r => r.RentalId == id);
            if (rental == null || rental.Status != "Active") return RedirectToAction(nameof(Index));

            rental.Status = "Completed";
            rental.Car.Status = "Available";
            await _context.SaveChangesAsync();

            TempData["Success"] = "Retour du véhicule enregistré.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Rentals/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var rental = await _context.Rentals.Include(r => r.Car).FirstOrDefaultAsync(r => r.RentalId == id);
            if (rental == null || rental.Status != "Active") return RedirectToAction(nameof(Index));

            rental.Status = "Cancelled";
            rental.Car.Status = "Available";
            await _context.SaveChangesAsync();

            TempData["Success"] = "Location annulée.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Rentals/Extend/5  (the client keeps the car longer)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Extend(int id, DateOnly newEndDate)
        {
            var rental = await _context.Rentals.Include(r => r.Car).FirstOrDefaultAsync(r => r.RentalId == id);
            if (rental == null || rental.Status != "Active") return RedirectToAction(nameof(Index));

            if (newEndDate <= rental.EndDate)
            {
                TempData["Error"] = "La nouvelle date doit être après la date de fin actuelle.";
                return RedirectToAction(nameof(Details), new { id });
            }

            int extraDays = newEndDate.DayNumber - rental.EndDate.DayNumber;
            rental.EndDate = newEndDate;
            rental.TotalPrice = rental.TotalPrice + extraDays * rental.Car.PricePerDay;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Location prolongée de " + extraDays + " jour(s).";
            return RedirectToAction(nameof(Details), new { id });
        }

        // ---------- private methods ----------

        // Fills the two drop-down lists of the form
        private async Task FillDropDowns(int? selectedClientId, int? selectedCarId)
        {
            var clients = await _context.Clients.OrderBy(c => c.FullName).ToListAsync();
            var cars = await _context.Cars
                .Where(c => c.Status == "Available")
                .OrderBy(c => c.Brand)
                .ToListAsync();

            var clientItems = clients.Select(c => new { c.ClientId, Text = c.FullName + " (" + c.Phone + ")" }).ToList();
            var carItems = cars.Select(c => new { c.CarId, Text = c.Brand + " " + c.Model + " (" + c.RegistrationNumber + ")" }).ToList();

            ViewData["ClientId"] = new SelectList(clientItems, "ClientId", "Text", selectedClientId);
            ViewData["CarId"] = new SelectList(carItems, "CarId", "Text", selectedCarId);

            // price + photo of each car, used by the JavaScript of the form
            var carsInfo = new Dictionary<string, object>();
            foreach (var car in cars)
            {
                carsInfo[car.CarId.ToString()] = new { price = car.PricePerDay, image = car.ImageUrl, name = car.Brand + " " + car.Model };
            }
            ViewBag.CarsJson = JsonSerializer.Serialize(carsInfo);
        }
    }
}
