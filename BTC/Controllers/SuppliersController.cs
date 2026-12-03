using BTC.Data;
using BTC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BTC.Controllers
{
    public class SuppliersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SuppliersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // List + advanced search (one criterion per Supplier attribute)
        public async Task<IActionResult> Index(string? companyName, string? city, string? email,
            string? phone, DateTime? dateFrom, DateTime? dateTo, int? ratingMin, int? ratingMax, bool? isActive)
        {
            // the submitted values are kept so the form can show them again
            ViewBag.CompanyName = companyName;
            ViewBag.City = city;
            ViewBag.Email = email;
            ViewBag.Phone = phone;
            ViewBag.DateFrom = dateFrom?.ToString("yyyy-MM-dd");
            ViewBag.DateTo = dateTo?.ToString("yyyy-MM-dd");
            ViewBag.RatingMin = ratingMin;
            ViewBag.RatingMax = ratingMax;
            ViewBag.IsActive = isActive;

            try
            {
                var suppliers = _context.Suppliers.AsQueryable();

                if (!string.IsNullOrWhiteSpace(companyName))
                    suppliers = suppliers.Where(f => f.CompanyName.Contains(companyName));

                if (!string.IsNullOrWhiteSpace(city))
                    suppliers = suppliers.Where(f => f.City.Contains(city));

                if (!string.IsNullOrWhiteSpace(email))
                    suppliers = suppliers.Where(f => f.Email != null && f.Email.Contains(email));

                if (!string.IsNullOrWhiteSpace(phone))
                    suppliers = suppliers.Where(f => f.Phone != null && f.Phone.Contains(phone));

                if (dateFrom.HasValue)
                    suppliers = suppliers.Where(f => f.CreationDate >= dateFrom.Value);

                if (dateTo.HasValue)
                    suppliers = suppliers.Where(f => f.CreationDate <= dateTo.Value);

                if (ratingMin.HasValue)
                    suppliers = suppliers.Where(f => f.Rating >= ratingMin.Value);

                if (ratingMax.HasValue)
                    suppliers = suppliers.Where(f => f.Rating <= ratingMax.Value);

                if (isActive.HasValue)
                    suppliers = suppliers.Where(f => f.IsActive == isActive.Value);

                return View(await suppliers.OrderBy(f => f.CompanyName).ToListAsync());
            }
            catch (Exception)
            {
                ViewBag.Error = "Error while searching the suppliers.";
                return View(new List<Supplier>());
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            try
            {
                var supplier = await _context.Suppliers.FirstOrDefaultAsync(f => f.Id == id);
                if (supplier == null) return NotFound();
                return View(supplier);
            }
            catch (Exception)
            {
                TempData["Error"] = "Error while displaying the supplier.";
                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult Create()
        {
            return View(new Supplier());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CompanyName,City,Email,Phone,CreationDate,Rating,IsActive")] Supplier supplier)
        {
            if (!ModelState.IsValid) return View(supplier);
            try
            {
                _context.Suppliers.Add(supplier);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Error while saving to the database.");
                return View(supplier);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            try
            {
                var supplier = await _context.Suppliers.FindAsync(id);
                if (supplier == null) return NotFound();
                return View(supplier);
            }
            catch (Exception)
            {
                TempData["Error"] = "Error while loading the supplier.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CompanyName,City,Email,Phone,CreationDate,Rating,IsActive")] Supplier supplier)
        {
            if (id != supplier.Id) return NotFound();
            if (!ModelState.IsValid) return View(supplier);
            try
            {
                _context.Update(supplier);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Suppliers.Any(f => f.Id == id)) return NotFound();
                ModelState.AddModelError("", "This record was modified by another user.");
                return View(supplier);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Error while updating.");
                return View(supplier);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            try
            {
                var supplier = await _context.Suppliers.FirstOrDefaultAsync(f => f.Id == id);
                if (supplier == null) return NotFound();
                return View(supplier);
            }
            catch (Exception)
            {
                TempData["Error"] = "Error while loading the supplier.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var supplier = await _context.Suppliers.FindAsync(id);
                if (supplier != null)
                {
                    _context.Suppliers.Remove(supplier);
                    await _context.SaveChangesAsync();
                }
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Cannot delete.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
