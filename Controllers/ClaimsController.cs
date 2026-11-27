using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WALID_DEVBOX.Data;
using WALID_DEVBOX.Models;

namespace WALID_DEVBOX.Controllers
{
    public class ClaimsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ClaimsController> _logger;

        public ClaimsController(AppDbContext context, ILogger<ClaimsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string? searchString, string? status, int? itemId)
        {
            try
            {
                var query = _context.Claims.Include(c => c.Item).AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    query = query.Where(c =>
                        c.ClaimantName.Contains(searchString) ||
                        c.ClaimantEmail.Contains(searchString) ||
                        c.ClaimantPhone.Contains(searchString) ||
                        c.Notes.Contains(searchString) ||
                        (c.Item != null && c.Item.Name.Contains(searchString)));
                }

                if (!string.IsNullOrWhiteSpace(status))
                {
                    query = query.Where(c => c.Status == status);
                }

                if (itemId.HasValue)
                {
                    query = query.Where(c => c.ItemId == itemId.Value);
                }

                ViewBag.SearchString = searchString;
                ViewBag.Status = status;
                ViewBag.ItemId = new SelectList(await _context.Items.ToListAsync(), "Id", "Name", itemId);

                var claims = await query.OrderByDescending(c => c.ClaimDate).ToListAsync();
                return View(claims);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading claims");
                return View("Error");
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var claim = await _context.Claims.Include(c => c.Item)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (claim == null) return NotFound();

                return View(claim);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading claim");
                return View("Error");
            }
        }

        public async Task<IActionResult> Create()
        {
            try
            {
                ViewBag.ItemId = new SelectList(await _context.Items.ToListAsync(), "Id", "Name");
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading items");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Claim claim)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Claims.Add(claim);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.ItemId = new SelectList(await _context.Items.ToListAsync(), "Id", "Name", claim.ItemId);
                return View(claim);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating claim");
                return View("Error");
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var claim = await _context.Claims.FindAsync(id);
                if (claim == null) return NotFound();

                ViewBag.ItemId = new SelectList(await _context.Items.ToListAsync(), "Id", "Name", claim.ItemId);
                return View(claim);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading claim for editing");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Claim claim)
        {
            if (id != claim.Id) return NotFound();

            try
            {
                if (ModelState.IsValid)
                {
                    _context.Claims.Update(claim);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.ItemId = new SelectList(await _context.Items.ToListAsync(), "Id", "Name", claim.ItemId);
                return View(claim);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating claim");
                return View("Error");
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var claim = await _context.Claims.Include(c => c.Item)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (claim == null) return NotFound();

                return View(claim);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading claim for deletion");
                return View("Error");
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var claim = await _context.Claims.FindAsync(id);
                if (claim == null) return NotFound();

                _context.Claims.Remove(claim);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting claim");
                return View("Error");
            }
        }
    }
}
