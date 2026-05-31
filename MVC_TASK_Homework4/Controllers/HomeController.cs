using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_TASK_Homework4.DAL;
using MVC_TASK_Homework4.Models;
using System.Diagnostics;

namespace MVC_TASK_Homework4.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {List<Employee> employees=await _db.Employees
                .Include(e=>e.Position)
                .ToListAsync();
            return View(employees);
        }
        public async Task<IActionResult>Detail(int? Id)
        {
            if (Id is null)
            {
                return View();
            }
            Employee employee = await _db.Employees.Include(e => e.Position).FirstOrDefaultAsync(e => e.Id == Id);
            return View(employee);
        }
       
    }
}
