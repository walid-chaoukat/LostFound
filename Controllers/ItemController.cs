
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WALID_DEVBOX.Data;
using WALID_DEVBOX.Models;

namespace WALID_DEVBOX.Controllers
{
    public class ItemsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ItemsController> _logger;

        public ItemsController(AppDbContext context, ILogger<ItemsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string? searchString, int? categoryId)
        {
            try
            {
                var query = _context.Items.Include(i => i.Category).AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    query = query.Where(i =>
                        i.Name.Contains(searchString) ||
                        i.Description.Contains(searchString) ||
                        i.Location.Contains(searchString));
                }

                if (categoryId.HasValue)
                {
                    query = query.Where(i => i.CategoryId == categoryId.Value);
                }

                ViewBag.SearchString = searchString;
                ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", categoryId);

                var items = await query.ToListAsync();
                return View(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading items");
                return View("Error");
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var item = await _context.Items.Include(i => i.Category)
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (item == null) return NotFound();

                return View(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading item");
                return View("Error");
            }
        }

        public async Task<IActionResult> Create()
        {
            try
            {
                ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading categories");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Item item)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Items.Add(item);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", item.CategoryId);
                return View(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating item");
                return View("Error");
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var item = await _context.Items.FindAsync(id);
                if (item == null) return NotFound();

                ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", item.CategoryId);
                return View(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading item for editing");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Item item)
        {
            if (id != item.Id) return NotFound();

            try
            {
                if (ModelState.IsValid)
                {
                    _context.Items.Update(item);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", item.CategoryId);
                return View(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating item");
                return View("Error");
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var item = await _context.Items.Include(i => i.Category)
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (item == null) return NotFound();

                return View(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading item for deletion");
                return View("Error");
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var item = await _context.Items.FindAsync(id);
                if (item == null) return NotFound();

                _context.Items.Remove(item);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting item");
                return View("Error");
            }
        }
    }
}
