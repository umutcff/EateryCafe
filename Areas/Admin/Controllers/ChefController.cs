using System.Threading.Tasks;
using ChefSim8.Contexts;
using ChefSim8.Helpers;
using ChefSim8.Models;
using ChefSim8.ViewModels.ChefViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChefSim8.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ChefController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _envoriment;
        private readonly string _folderPath;

        public ChefController(AppDbContext context, IWebHostEnvironment envoriment)
        {
            _context = context;
            _envoriment = envoriment;
            _folderPath = Path.Combine(_envoriment.WebRootPath, "assets", "images");
        }

        public async Task<IActionResult> Index()
        {
            var chef = await _context.Chefs.Include(x=>x.Department).Select(x=> new ChefGetVM
            {
                DepartmentName=x.Department.Name,
                Description=x.Description,
                FullName=x.FullName,
                ImagePath=x.ImagePath,
                Id=x.Id,
            }).ToListAsync();

            return View(chef);
        }


        public async Task<IActionResult> Create()
        {
            await sendDepartmentViewBag();
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(ChefCreateVM vm)
        {
            await sendDepartmentViewBag();

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var existDepartment = await _context.Departments.AnyAsync(x=>x.Id==vm.DepartmentId);

            if (!existDepartment)
            {
                ModelState.AddModelError("", "Bele bir department movcud deyil");
                return View(vm);
            }

            if (!vm.Image.CheckSize(3))
            {
                ModelState.AddModelError("Image", "Daxil etdiyiniz sekil 3mb-dan kicik olmalidir");
                return View(vm);
            }

            if (!vm.Image.CheckType())
            {
                ModelState.AddModelError("Image", "Daxil etdiyiniz fayl image tipinde olmalidir!");
                return View(vm);
            }

            string uniqueImagePath = await vm.Image.FileUploadAsync(_folderPath);

            Chef chef = new()
            {
                FullName=vm.FullName,
                Description=vm.Description,
                DepartmentId=vm.DepartmentId,
                ImagePath= uniqueImagePath
            };

            await _context.Chefs.AddAsync(chef);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public  async Task<IActionResult> Delete(int id)
        {
            var deletedChef=await  _context.Chefs.FindAsync(id);

            if(deletedChef == null)
            {
                return BadRequest();
            }

            string deletedImagePath = Path.Combine(_folderPath, deletedChef.ImagePath);
            ExtensionMethods.DeletePath(deletedImagePath);

            _context.Chefs.Remove(deletedChef);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Update(int id)
        {
            await sendDepartmentViewBag();
            var updatedChef = await _context.Chefs.FindAsync(id);

            if(updatedChef is null)
            {
                return BadRequest();
            }

            ChefUpdateVM vm = new()
            {
                DepartmentId = updatedChef.DepartmentId,
                Description= updatedChef.Description,
                FullName= updatedChef.FullName,
            };

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Update(ChefUpdateVM vm)
        {
            await sendDepartmentViewBag();

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var isUpdateDepartment = await _context.Departments.AnyAsync(x => x.Id == vm.DepartmentId);

            if (!isUpdateDepartment)
            {
                ModelState.AddModelError("DepatmentId", "Bele bir department tapilmadi");
                return View(vm);
            }

            if (!vm.Image.CheckSize(3))
            {
                ModelState.AddModelError("Image", "Daxil etdiyiniz sekil 3mb-dan kicik olmalidir");
                return View(vm);
            }

            if (!vm.Image.CheckType())
            {
                ModelState.AddModelError("Image", "Daxil etdiyiniz fayl image tipinde olmalidir!");
                return View(vm);
            }

            var updatedChef = await _context.Chefs.FindAsync(vm.Id);

            if (updatedChef != null)
            {
                return BadRequest();
            }

            updatedChef.FullName = vm.FullName;
            updatedChef.Description = vm.Description;
            updatedChef.DepartmentId = vm.DepartmentId;

            if (vm.Image != null)
            {
                var updatedImagePath = await vm.Image.FileUploadAsync(_folderPath);
                var oldImagePath = Path.Combine(_folderPath, updatedChef.ImagePath);
                ExtensionMethods.DeletePath(oldImagePath);
                updatedChef.ImagePath = updatedImagePath;
            }

            _context.Chefs.Update(updatedChef);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }










        private async Task sendDepartmentViewBag()
        {
            var department = await _context.Departments.Select(x => new SelectListItem
            {
                Value=x.Id.ToString(),
                Text=x.Name

            }).ToListAsync();

            ViewBag.Department = department;
        }
    }
}
