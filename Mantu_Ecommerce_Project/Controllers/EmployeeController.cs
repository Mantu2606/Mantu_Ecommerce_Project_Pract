using Mantu_Ecommerce_Project.Data;
using Mantu_Ecommerce_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Mantu_Ecommerce_Project.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context; 

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var data = _context.employees.Include(e => e.departments); 
            return View(await data.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewBag.DepartmentId = new SelectList(_context.departments, "DepartmentId", "DepartmentName");
            return View(); 
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.employees.Add(employee);
                await _context.SaveChangesAsync(); 
                return RedirectToAction(nameof(Index));
            }
            ViewBag.DepartmentId = new SelectList(_context.departments, "DepartmentId", "DepartmentName", employee.DepartmentId); 
            return View(employee);
        }

		public async Task<IActionResult> Edit(int id)
		{
			var employee = await _context.employees.FindAsync(id);

			ViewBag.DepartmentId = new SelectList(
				_context.departments,
				"DepartmentId",
				"DepartmentName",
				employee.DepartmentId
			);

			return View(employee);
		}
        [HttpPost]
        [ValidateAntiForgeryToken] 
        public async Task<IActionResult> Edit(int id , Employee employee)
        {
            if (id != employee.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.employees.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

		public async Task<IActionResult> Delete(int id)
		{
			var employee = await _context.employees
				.Include(e => e.departments)
				.FirstOrDefaultAsync(e => e.Id == id);

			return View(employee);
		}

		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var employee = await _context.employees.FindAsync(id);
			_context.employees.Remove(employee);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}
	}
}
 ;