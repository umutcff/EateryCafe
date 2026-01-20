using System.Diagnostics;
using System.Threading.Tasks;
using ChefSim8.Contexts;
using ChefSim8.Models;
using ChefSim8.ViewModels.ChefViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChefSim8.Controllers
{
  
    public class HomeController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var result= await _context.Chefs.Include(x=>x.Department).Select(x=>new ChefGetVM
            {
                FullName=x.FullName,
                DepartmentName=x.Department.Name,
                Description=x.Description,
                ImagePath=x.ImagePath,


            }).ToListAsync();

            return View(result);
        }
    }
}
