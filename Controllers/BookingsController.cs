using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBeachCabins.Data;
using SmartBeachCabins.Models;

namespace SmartBeachCabins.Controllers
{
    [Authorize] // لازم تسجل دخول عشان تحجز
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Bookings/Create?cabinId=5
        // GET: Bookings/Create?cabinId=5
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Create(int cabinId)
        {
            var cabin = await _context.Cabins.FindAsync(cabinId);
            if (cabin == null)
            {
                return NotFound();
            }

            if (!cabin.IsAvailable)
            {
                TempData["ErrorMessage"] = "هذه الكابينة غير متاحة للحجز حاليًا.";
                return RedirectToAction("Details", "Cabins", new { id = cabinId });
            }

            ViewBag.Cabin = cabin;

            var booking = new Booking
            {
                CabinId = cabinId,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1)
            };
            return View(booking);
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CabinId,StartDate,EndDate")] Booking booking)
        {
            var cabin = await _context.Cabins.FindAsync(booking.CabinId);

            if (cabin == null)
            {
                return NotFound();
            }

            if (!cabin.IsAvailable)
            {
                ModelState.AddModelError("", "هذه الكابينة غير متاحة للحجز حاليًا.");
            }

            ModelState.Remove("UserId");

            // التحقق من صحة التواريخ
            if (booking.StartDate >= booking.EndDate)
            {
                ModelState.AddModelError("", "تاريخ النهاية يجب أن يكون بعد تاريخ البداية");
            }

            if (booking.StartDate < DateTime.Today)
            {
                ModelState.AddModelError("", "لا يمكن الحجز بتاريخ ماضي");
            }

            // التحقق من عدم تعارض الحجز مع حجوزات أخرى لنفس الكابينة
            bool isOverlapping = await _context.Bookings.AnyAsync(b =>
                b.CabinId == booking.CabinId &&
                b.Status == "Confirmed" &&
                booking.StartDate < b.EndDate &&
                booking.EndDate > b.StartDate);

            if (isOverlapping)
            {
                ModelState.AddModelError("", "الكابينة محجوزة بالفعل في هذه التواريخ");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Cabin = cabin;
                return View(booking);
            }

            var userId = _userManager.GetUserId(User);
            booking.UserId = userId!;
            booking.TotalPrice = (decimal)(booking.EndDate - booking.StartDate).TotalDays * cabin.PricePerDay;
            booking.Status = "Confirmed";
            booking.CreatedAt = DateTime.Now;

            _context.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyBookings));
        }

        // GET: Bookings/MyBookings
        public async Task<IActionResult> MyBookings()
        {
            var userId = _userManager.GetUserId(User);
            var bookings = await _context.Bookings
                .Include(b => b.Cabin)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(bookings);
        }

        // POST: Bookings/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = _userManager.GetUserId(User);
            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (booking == null)
            {
                return NotFound();
            }

            booking.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // GET: Bookings/GetBookedDates?cabinId=5
        [HttpGet]
        public async Task<IActionResult> GetBookedDates(int cabinId)
        {
            var bookedRanges = await _context.Bookings
                .Where(b => b.CabinId == cabinId && b.Status == "Confirmed")
                .Select(b => new { start = b.StartDate.ToString("yyyy-MM-dd"), end = b.EndDate.ToString("yyyy-MM-dd") })
                .ToListAsync();

            return Json(bookedRanges);
        }
    }
}