using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_TASK_Homework4.Areas.ViewModels.Employees;
using MVC_TASK_Homework4.DAL;
using MVC_TASK_Homework4.Models;
using MVC_TASK_Homework4.Utilities;

namespace MVC_TASK_Homework4.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public EmployeeController(AppDbContext db,IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Employee> employees = await _db
                .Employees
                .Include(e=>e.Position)
                .ToListAsync();
            return View(employees);
        }
        public async Task<IActionResult>Add()
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Add(AddEmployeeVM addEmployeeVM)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            if (!ModelState.IsValid) { return View(addEmployeeVM); }
            if(addEmployeeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Imagefile is null");
                return View();
            }
            else
            {
                if(!addEmployeeVM.ImageFile.ContentType.Contains("image/"))
                {
                    ModelState.AddModelError("ImageFile", "Imagefile is not an image");
                    return View();
                }
                if (addEmployeeVM.ImageFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile", "Imagefile is TOO HEAVY FOR APP");
                    return View();
                }
            }
            Employee employee = new Employee
            {
                Name = addEmployeeVM.Name,
                SurName = addEmployeeVM.SurName,
                Description = addEmployeeVM.Description,
                PositionId = addEmployeeVM.PositionId,

            };
            employee.ImageUrl = addEmployeeVM.ImageFile.SaveImage(_env, "uploads/employee");
            await _db.Employees.AddAsync(employee);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult>Delete(int? Id)
        {
            Employee employee = await _db.Employees.FindAsync(Id);
            employee.IsDeleted=true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? Id)
        {
            Employee employee = await _db.Employees.FindAsync(Id);
            employee.IsDeleted =false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult>Update(int Id)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            Employee employee = await _db.Employees.FindAsync(Id);
            UpdateEmployeeVM updateEmployeeVM = new UpdateEmployeeVM()
            {
                Id = employee.Id,
                Name = employee.Name,
                SurName = employee.SurName,
                Description = employee.Description,
                PositionId = employee.PositionId,
                ImageUrl = employee.ImageUrl,
            };

            return View(updateEmployeeVM);
        }
        [HttpPost]
        public async Task<IActionResult>Update(UpdateEmployeeVM updateEmployeeVM)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            if (!ModelState.IsValid) { return View(updateEmployeeVM); }
            if (updateEmployeeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Imagefile is null");
                return View();
            }
            else
            {
                if (!updateEmployeeVM.ImageFile.ContentType.Contains("image/"))
                {
                    ModelState.AddModelError("ImageFile", "Imagefile is not an image");
                    return View();
                }
                if (updateEmployeeVM.ImageFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile", "Imagefile is TOO HEAVY FOR APP");
                    return View();
                }
            }
            Employee oldempoyee = await _db.Employees.FindAsync(updateEmployeeVM.Id);
            oldempoyee.Name = updateEmployeeVM.Name;
            oldempoyee.SurName = updateEmployeeVM.SurName;
            oldempoyee.Description = updateEmployeeVM.Description;
            oldempoyee.PositionId=updateEmployeeVM.PositionId;
            oldempoyee.ImageUrl=updateEmployeeVM.ImageFile.SaveImage(_env, "uploads/employee");
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
