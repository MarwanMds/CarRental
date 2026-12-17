using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRental.Data;
using CarRental.Helpers;
using CarRental.Models;

namespace CarRental.Controllers
{
    public class CarsController : Controller
    {
        private readonly CarRentalContext _context;

        public CarsController(CarRentalContext context)
        {
            _context = context;
        }

        // GET: Cars/Shop  (catalogue with photos)
        public async Task<IActionResult> Shop(string? search, string? statusFilter, string? sort)
        {
            var allCars = await _context.Cars.ToListAsync();
            var cars = FilterCars(allCars, search, statusFilter);

            // sorting
            if (sort == "price_asc") cars = cars.OrderBy(c => c.PricePerDay).ToList();
            else if (sort == "price_desc") cars = cars.OrderByDescending(c => c.PricePerDay).ToList();
            else if (sort == "newest") cars = cars.OrderByDescending(c => c.Year).ToList();
            else cars = cars.OrderBy(c => c.Status == "Available" ? 0 : 1).ThenBy(c => c.Brand).ToList();

            // for a rented car we show the date when it comes back
            var activeRentals = await _context.Rentals.Where(r => r.Status == "Active").ToListAsync();
            var returnDates = new Dictionary<int, DateOnly>();
            foreach (var rental in activeRentals)
            {
                returnDates[rental.CarId] = rental.EndDate;
            }

            ViewBag.Search = search;
            ViewBag.StatusFilter = statusFilter ?? "All";
            ViewBag.Sort = sort ?? "";
            ViewBag.ReturnDates = returnDates;
            ViewBag.CountAll = allCars.Count;
            ViewBag.CountAvailable = allCars.Count(c => c.Status == "Available");
            ViewBag.CountRented = allCars.Count(c => c.Status == "Rented");
            ViewBag.CountMaintenance = allCars.Count(c => c.Status == "Maintenance");

            return View(cars);
        }

        // GET: Cars  (management table)
        public async Task<IActionResult> Index(string? search, string? statusFilter)
        {
            var allCars = await _context.Cars.ToListAsync();
            var cars = FilterCars(allCars, search, statusFilter).OrderByDescending(c => c.CarId).ToList();

            ViewBag.Search = search;
            ViewBag.StatusFilter = statusFilter ?? "All";
            return View(cars);
        }

        // GET: Cars/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var car = await _context.Cars.FirstOrDefaultAsync(c => c.CarId == id);
            if (car == null) return NotFound();

            var vm = new CarDetailsViewModel();
            vm.Car = car;
            vm.Rentals = await _context.Rentals
                .Include(r => r.Client)
                .Include(r => r.Payments)
                .Where(r => r.CarId == id)
                .OrderByDescending(r => r.StartDate)
                .ToListAsync();
            vm.Expenses = await _context.Expenses
                .Where(e => e.CarId == id)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();

            vm.Revenue = vm.Rentals.Where(r => r.Status != "Cancelled").Sum(r => r.PaidAmount);
            vm.TotalExpenses = vm.Expenses.Sum(e => e.Amount);

            return View(vm);
        }

        // GET: Cars/Create
        public IActionResult Create()
        {
            return View(new Car());
        }

        // POST: Cars/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Brand,Model,Year,RegistrationNumber,Color,PricePerDay,Status")] Car car, IFormFile? photo)
        {
            await CheckCar(car);

            if (!ModelState.IsValid) return View(car);

            _context.Cars.Add(car);
            await _context.SaveChangesAsync();

            await SavePhoto(car.CarId, photo);

            TempData["Success"] = "Véhicule ajouté avec succès.";
            return RedirectToAction(nameof(Shop));
        }

        // GET: Cars/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var car = await _context.Cars.FindAsync(id);
            if (car == null) return NotFound();

            return View(car);
        }

        // POST: Cars/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CarId,Brand,Model,Year,RegistrationNumber,Color,PricePerDay,Status")] Car car, IFormFile? photo)
        {
            if (id != car.CarId) return NotFound();

            await CheckCar(car);

            if (!ModelState.IsValid) return View(car);

            _context.Cars.Update(car);
            await _context.SaveChangesAsync();

            await SavePhoto(car.CarId, photo);

            TempData["Success"] = "Véhicule mis à jour.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Cars/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var car = await _context.Cars.FirstOrDefaultAsync(c => c.CarId == id);
            if (car == null) return NotFound();

            return View(car);
        }

        // POST: Cars/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null) return RedirectToAction(nameof(Index));

            bool hasRentals = await _context.Rentals.AnyAsync(r => r.CarId == id);
            if (hasRentals)
            {
                ViewBag.ErrorMessage = "Impossible de supprimer ce véhicule : il a déjà des locations.";
                return View("Delete", car);
            }

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Véhicule supprimé.";
            return RedirectToAction(nameof(Index));
        }

        // ---------- private methods ----------

        // Search + status filter (used by Shop and Index)
        private static List<Car> FilterCars(List<Car> cars, string? search, string? statusFilter)
        {
            if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "All")
            {
                cars = cars.Where(c => c.Status == statusFilter).ToList();
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string text = search.ToLower();
                cars = cars.Where(c => c.Brand.ToLower().Contains(text)
                                    || c.Model.ToLower().Contains(text)
                                    || c.Color.ToLower().Contains(text)
                                    || c.RegistrationNumber.ToLower().Contains(text)).ToList();
            }

            return cars;
        }

        // Extra validation for Create and Edit
        private async Task CheckCar(Car car)
        {
            int maxYear = DateTime.Today.Year + 1;
            if (car.Year < 1980 || car.Year > maxYear)
            {
                ModelState.AddModelError("Year", "L'année doit être entre 1980 et " + maxYear + ".");
            }

            // the registration number must be unique
            bool exists = await _context.Cars.AnyAsync(c => c.RegistrationNumber == car.RegistrationNumber && c.CarId != car.CarId);
            if (exists)
            {
                ModelState.AddModelError("RegistrationNumber", "Ce matricule existe déjà.");
            }
        }

        // Saves the photo as wwwroot/images/cars/car_{id}.jpg
        private async Task SavePhoto(int carId, IFormFile? photo)
        {
            if (photo == null || photo.Length == 0) return;

            string ext = Path.GetExtension(photo.FileName).ToLower();
            string[] allowed = { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowed.Contains(ext)) return;

            string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "cars");
            Directory.CreateDirectory(folder);

            // delete the old photo of this car
            foreach (string oldExt in allowed)
            {
                string oldFile = Path.Combine(folder, "car_" + carId + oldExt);
                if (System.IO.File.Exists(oldFile)) System.IO.File.Delete(oldFile);
            }

            string path = Path.Combine(folder, "car_" + carId + ext);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await photo.CopyToAsync(stream);
            }
        }
    }
}
