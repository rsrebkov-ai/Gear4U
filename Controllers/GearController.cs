using Gear4U.Data;
using Gear4U.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gear4U.Controllers
{
    public class GearController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GearController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string category)
        {
            IQueryable<GearItem> items = _context.GearItems;

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                items = items.Where(g =>
                    g.Name.Contains(searchString) ||
                    g.Brand.Contains(searchString) ||
                    g.Description.Contains(searchString));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                items = items.Where(g => g.Category == category);
            }

            var result = await items
                .OrderByDescending(g => g.IsStoreListing)
                .ThenBy(g => g.Name)
                .ToListAsync();

            ViewBag.SearchString = searchString;
            ViewBag.Category = category;

            return View(result);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gearItem = await _context.GearItems.FirstOrDefaultAsync(g => g.Id == id);

            if (gearItem == null)
            {
                return NotFound();
            }

            return View(gearItem);
        }

        [HttpGet]
        public IActionResult Sell()
        {
            var model = new GearItem
            {
                SellerName = "",
                Condition = "Used",
                IsStoreListing = false,
                ImageUrl = "/images/products/default-gear.jpg"
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sell(GearItem gearItem)
        {
            gearItem.IsStoreListing = false;

            if (string.IsNullOrWhiteSpace(gearItem.ImageUrl))
            {
                gearItem.ImageUrl = "/images/products/default-gear.jpg";
            }

            if (!ModelState.IsValid)
            {
                return View(gearItem);
            }

            _context.GearItems.Add(gearItem);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your gear was added successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gearItem = await _context.GearItems.FindAsync(id);

            if (gearItem == null)
            {
                return NotFound();
            }

            return View(gearItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GearItem gearItem)
        {
            if (id != gearItem.Id)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(gearItem.ImageUrl))
            {
                gearItem.ImageUrl = "/images/products/default-gear.jpg";
            }

            if (!ModelState.IsValid)
            {
                return View(gearItem);
            }

            try
            {
                _context.Update(gearItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Listing updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.GearItems.AnyAsync(g => g.Id == gearItem.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gearItem = await _context.GearItems.FirstOrDefaultAsync(g => g.Id == id);

            if (gearItem == null)
            {
                return NotFound();
            }

            return View(gearItem);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gearItem = await _context.GearItems.FindAsync(id);

            if (gearItem != null)
            {
                _context.GearItems.Remove(gearItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Listing deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}