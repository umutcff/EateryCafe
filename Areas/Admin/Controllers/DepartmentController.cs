using System.Threading.Tasks;
using ChefSim8.Contexts;
using ChefSim8.Models;
using ChefSim8.ViewModels.DepartmentViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChefSim8.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DepartmentController(AppDbContext _context) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var department = await _context.Departments.Select(x => new DepartmentGetVM
            {
                Id = x.Id,
                Name = x.Name

            }).ToListAsync();
            return View(department);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(DepartmentCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Department department = new()
            {
                Name = vm.Name,
            };

            await _context.AddAsync(department);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int id)
        {
            var deletedDep = await _context.Departments.FindAsync(id);

            if (deletedDep == null)
            {
                return BadRequest();

            }

            _context.Departments.Remove(deletedDep);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



        public async Task<IActionResult> Update(int id)
        {
            var updatedDep = await _context.Departments.FindAsync(id);

            if (updatedDep == null)
            {
                return BadRequest();

            }

            DepartmentUpdateVM vm = new()
            {
                Name= updatedDep.Name,
            };

            
            return View(vm);

        }

        [HttpPost]
        public async Task<IActionResult> Update(DepartmentUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var updatedDep = await _context.Departments.FindAsync(vm.Id);

            if (updatedDep == null)
            {
                return BadRequest();
            }

            updatedDep.Name = vm.Name;

            _context.Departments.Update(updatedDep);
            await _context.SaveChangesAsync();  
            return RedirectToAction(nameof(Index));

        }
    }
}
