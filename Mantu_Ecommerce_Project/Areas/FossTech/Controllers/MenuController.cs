using Mantu_Ecommerce_Project.Data;
using Mantu_Ecommerce_Project.Models.Menu;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mantu_Ecommerce_Project.Areas.FossTech.Controllers
{
    [Area("Fosstech")]
    [Authorize]
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MenuController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: Fosstech/Menus
        public async Task<IActionResult> Index()
        {
            return View(await _context.Menus.OrderBy(m => m.Order).ToListAsync());
        }
        // GET: Fosstech/Menus/Details/5

        public async Task<IActionResult> Details(int? id)
        {
            if(id == null)
            {
                return NotFound();
            } 

            var menu = await _context.Menus.FirstOrDefaultAsync(m => m.Id == id);
           if(menu == null)
            {
                return NotFound();
            } 
           return View(menu);
        }

        // Get : Fosstech/Menus/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST : Fosstech/Menus/Create
        [HttpPost] 
        [ValidateAntiForgeryToken] 
        public async Task<IActionResult> Create(Menu menu)
        {
            if (ModelState.IsValid)
            {
                _context.Add(menu);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(menu);
        }

        // GET: Fosstech/Menus/Edit/5 
        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null)
            {
                return NotFound();
            } 
            var menu = await _context.Menus.FindAsync(id); 
           if(menu == null)
            {
                return NotFound();
            } 
            return View(menu);
        }
        [HttpPost]
        [ValidateAntiForgeryToken] 
        public async Task<IActionResult> Edit(int id , Menu menu)
        {
            if(id != menu.Id)
            {
                return NotFound();
            } 
            if(ModelState.IsValid)
            {
                try
                {
                    _context.Update(menu);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    //if(!MenuExists(menu.Id))
                    //{
                    //    return NotFound();
                    //}
                    //else
                    //{
                    //    throw;
                    //}
                }
                return RedirectToAction(nameof(Index));
            }
            return View(menu);
        }
    }
}
