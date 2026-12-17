using System.Net.Mail;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRental.Data;
using CarRental.Models;

namespace CarRental.Controllers
{
    public class ClientsController : Controller
    {
        private readonly CarRentalContext _context;

        public ClientsController(CarRentalContext context)
        {
            _context = context;
        }

        // GET: Clients
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Clients.Include(c => c.Rentals).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.FullName.Contains(search)
                                      || c.Phone.Contains(search)
                                      || (c.Email != null && c.Email.Contains(search)));
            }

            ViewBag.Search = search;
            return View(await query.OrderByDescending(c => c.ClientId).ToListAsync());
        }

        // GET: Clients/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var client = await _context.Clients
                .Include(c => c.Rentals).ThenInclude(r => r.Car)
                .Include(c => c.Rentals).ThenInclude(r => r.Payments)
                .FirstOrDefaultAsync(c => c.ClientId == id);

            if (client == null) return NotFound();
            return View(client);
        }

        // GET: Clients/Create
        public IActionResult Create()
        {
            return View(new Client());
        }

        // POST: Clients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FullName,Phone,Email,Address")] Client client)
        {
            await CheckClient(client);

            if (!ModelState.IsValid) return View(client);

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Client ajouté avec succès.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Clients/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var client = await _context.Clients.FindAsync(id);
            if (client == null) return NotFound();

            return View(client);
        }

        // POST: Clients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClientId,FullName,Phone,Email,Address")] Client client)
        {
            if (id != client.ClientId) return NotFound();

            await CheckClient(client);

            if (!ModelState.IsValid) return View(client);

            _context.Clients.Update(client);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Client mis à jour.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Clients/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var client = await _context.Clients.FirstOrDefaultAsync(c => c.ClientId == id);
            if (client == null) return NotFound();

            return View(client);
        }

        // POST: Clients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return RedirectToAction(nameof(Index));

            bool hasRentals = await _context.Rentals.AnyAsync(r => r.ClientId == id);
            if (hasRentals)
            {
                ViewBag.ErrorMessage = "Impossible de supprimer ce client : il a déjà des locations.";
                return View("Delete", client);
            }

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Client supprimé.";
            return RedirectToAction(nameof(Index));
        }

        // ---------- private methods ----------

        // Extra validation for Create and Edit
        private async Task CheckClient(Client client)
        {
            if (!string.IsNullOrWhiteSpace(client.Email) && !IsValidEmail(client.Email))
            {
                ModelState.AddModelError("Email", "Format d'e-mail invalide.");
            }

            bool phoneExists = await _context.Clients.AnyAsync(c => c.Phone == client.Phone && c.ClientId != client.ClientId);
            if (phoneExists)
            {
                ModelState.AddModelError("Phone", "Un client avec ce téléphone existe déjà.");
            }

            if (!string.IsNullOrWhiteSpace(client.Email))
            {
                bool emailExists = await _context.Clients.AnyAsync(c => c.Email == client.Email && c.ClientId != client.ClientId);
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "Un client avec cet e-mail existe déjà.");
                }
            }
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var address = new MailAddress(email);
                return address.Address == email && email.Contains('.');
            }
            catch
            {
                return false;
            }
        }
    }
}
