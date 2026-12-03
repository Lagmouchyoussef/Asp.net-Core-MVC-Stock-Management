using BTC.Data;
using BTC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BTC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private void LoadCategories(int? selection = null)
        {
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", selection);
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var list = await _context.Products.Include(p => p.Category).ToListAsync();
                return View(list);
            }
            catch (Exception)
            {
                ViewBag.Error = "Unable to load the product list.";
                return View(new List<Product>());
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            try
            {
                var product = await _context.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == id);
                if (product == null) return NotFound();
                return View(product);
            }
            catch (Exception)
            {
                TempData["Error"] = "Error while displaying the product.";
                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult Create()
        {
            try
            {
                LoadCategories();
            }
            catch (Exception)
            {
                ViewBag.Error = "Unable to load the categories.";
            }
            return View(new Product());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Price,Quantity,CategoryId")] Product product)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Products.Add(product);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Error while saving to the database.");
            }
            LoadCategories(product.CategoryId);
            return View(product);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null) return NotFound();
                LoadCategories(product.CategoryId);
                return View(product);
            }
            catch (Exception)
            {
                TempData["Error"] = "Error while loading the product.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Price,Quantity,CategoryId")] Product product)
        {
            if (id != product.Id) return NotFound();
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(p => p.Id == id)) return NotFound();
                ModelState.AddModelError("", "This record was modified by another user.");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Error while updating.");
            }
            LoadCategories(product.CategoryId);
            return View(product);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            try
            {
                var product = await _context.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == id);
                if (product == null) return NotFound();
                return View(product);
            }
            catch (Exception)
            {
                TempData["Error"] = "Error while loading the product.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product != null)
                {
                    _context.Products.Remove(product);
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
