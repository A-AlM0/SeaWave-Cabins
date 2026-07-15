using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBeachCabins.Data;
using SmartBeachCabins.Models;

namespace SmartBeachCabins.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CabinsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CabinsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Cabins
        public async Task<IActionResult> Index()
        {
            var cabins = await _context.Cabins.ToListAsync();
            return View(cabins);
        }

        // GET: Admin/Cabins/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Cabins/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,PricePerDay,Capacity,ImageUrl,LocationUrl,IsAvailable")] Cabin cabin)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cabin);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cabin);
        }

        // GET: Admin/Cabins/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var cabin = await _context.Cabins.FindAsync(id);
            if (cabin == null) return NotFound();

            return View(cabin);
        }

        // POST: Admin/Cabins/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,PricePerDay,Capacity,ImageUrl,LocationUrl,IsAvailable")] Cabin cabin)
        {
            if (id != cabin.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cabin);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CabinExists(cabin.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(cabin);
        }

        // GET: Admin/Cabins/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var cabin = await _context.Cabins.FirstOrDefaultAsync(m => m.Id == id);
            if (cabin == null) return NotFound();

            return View(cabin);
        }

        // POST: Admin/Cabins/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cabin = await _context.Cabins.FindAsync(id);
            if (cabin != null)
            {
                _context.Cabins.Remove(cabin);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CabinExists(int id)
        {
            return _context.Cabins.Any(e => e.Id == id);
        }
    }
}