using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBeachCabins.Data;
using SmartBeachCabins.Models;
using Microsoft.AspNetCore.Authorization;

namespace SmartBeachCabins.Controllers
{
    public class CabinsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CabinsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cabins
        public async Task<IActionResult> Index()
        {
            var cabins = await _context.Cabins.ToListAsync();
            return View(cabins);
        }

        // GET: Cabins/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cabin = await _context.Cabins
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cabin == null)
            {
                return NotFound();
            }

            return View(cabin);
        }

       
    }
}