
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WALID_DEVBOX.Data;
using WALID_DEVBOX.Models;

namespace WALID_DEVBOX.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(AppDbContext context, ILogger<CategoriesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string? searchString)
        {
            try
            {
                var query = _context.Categories.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    query = query.Where(c =>
                        c.Name.Contains(searchString) ||
                        c.Description.Contains(searchString));
                }

                ViewBag.SearchString = searchString;

                var categories = await query.ToListAsync();
                return View(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading categories");
                return View("Error");
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var category = await _context.Categories.FindAsync(id);

                if (category == null) return NotFound();

                return View(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading category");
                return View("Error");
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Categories.Add(category);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                return View(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category");
                return View("Error");
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var category = await _context.Categories.FindAsync(id);

                if (category == null) return NotFound();

                return View(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading category for editing");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.Id) return NotFound();

            try
            {
                if (ModelState.IsValid)
                {
                    _context.Categories.Update(category);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                return View(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category");
                return View("Error");
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var category = await _context.Categories.FindAsync(id);

                if (category == null) return NotFound();

                return View(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading category for deletion");
                return View("Error");
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var category = await _context.Categories.FindAsync(id);

                if (category == null) return NotFound();

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category");
                return View("Error");
            }
        }
    }
}
