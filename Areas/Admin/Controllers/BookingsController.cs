using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBeachCabins.Data;

namespace SmartBeachCabins.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Bookings
        public async Task<IActionResult> Index()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Cabin)
                .Include(b => b.User)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(bookings);
        }

        // POST: Admin/Bookings/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return Json(new { success = false, message = "الحجز غير موجود" });
            }

            booking.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // POST: Admin/Bookings/Confirm/5
        // POST: Admin/Bookings/Confirm/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return Json(new { success = false, message = "الحجز غير موجود" });
            }

            // التحقق من عدم تعارض الحجز مع حجوزات أخرى مؤكدة لنفس الكابينة
            bool isOverlapping = await _context.Bookings.AnyAsync(b =>
                b.Id != booking.Id &&
                b.CabinId == booking.CabinId &&
                b.Status == "Confirmed" &&
                booking.StartDate < b.EndDate &&
                booking.EndDate > b.StartDate);

            if (isOverlapping)
            {
                return Json(new { success = false, message = "لا يمكن التأكيد، الكابينة محجوزة بالفعل في نفس الفترة." });
            }

            booking.Status = "Confirmed";
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // POST: Admin/Bookings/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true });
        }
    }
}