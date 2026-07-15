using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBeachCabins.Data;
using SmartBeachCabins.Models;

namespace SmartBeachCabins.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public DashboardController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.FirstName = user?.FirstName;
            ViewBag.LastName = user?.LastName;

            ViewBag.TotalCabins = await _context.Cabins.CountAsync();
            ViewBag.AvailableCabins = await _context.Cabins.CountAsync(c => c.IsAvailable);
            ViewBag.TotalBookings = await _context.Bookings.CountAsync(b => b.Status == "Confirmed");
            ViewBag.TotalUsers = _userManager.Users.Count();
            ViewBag.TotalRevenue = await _context.Bookings
                .Where(b => b.Status == "Confirmed")
                .SumAsync(b => b.TotalPrice);

            return View();
        }
    }
}