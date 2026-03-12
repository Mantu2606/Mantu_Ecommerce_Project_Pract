using Mantu_Ecommerce_Project.Data;
using Mantu_Ecommerce_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mantu_Ecommerce_Project.Controllers
{
    public class HabbitsController : Controller
    {
        private readonly ApplicationDbContext _context; 

        public HabbitsController(ApplicationDbContext context)
        {
            _context = context; 
        }

        // Read List
        public async Task<IActionResult> Index()
        {
            var habbits = await _context.habbits.ToListAsync(); 
            return View(habbits);
        }

        // Create get 
        public IActionResult Create()
        {
            return View();
        }

        // Create Post 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Habbits habbits)
        {
            if (ModelState.IsValid)
            {
                _context.habbits.Add(habbits); 
                await _context.SaveChangesAsync(); 
                return RedirectToAction(nameof(Index));
            } 
            return View(habbits);
        }

        public async Task<IActionResult> Edit( int id)
        {
            var habbit = await _context.habbits.FindAsync(id);
            if (habbit == null)
            {
                return NotFound(); 
            }

            return View(habbit); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Habbits habbits)
        {
            if (id != habbits.id)
            {
                return NotFound(); 
            }

            if (ModelState.IsValid)
            {
                _context.Update(habbits); 
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); 
            }
            return View(habbits);   
        }

		public async Task<IActionResult> Delete(int id)
		{
			var habbit = await _context.habbits.FindAsync(id);
			if (habbit == null)
				return NotFound();

			return View(habbit);
		}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> deleteConfirmed(int id)
        {
            var habbit = await _context.habbits.FindAsync(id); 
            _context.habbits.Remove(habbit);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index)); 
        }
	}
}
