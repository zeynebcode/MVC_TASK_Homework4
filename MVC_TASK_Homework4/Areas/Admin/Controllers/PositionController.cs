using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_TASK_Homework4.Areas.ViewModels.Positions;
using MVC_TASK_Homework4.DAL;
using MVC_TASK_Homework4.Models;

namespace MVC_TASK_Homework4.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _db;

        public PositionController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Position> positions = await _db.Positions.ToListAsync();
            return View(positions);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Add(AddPositionVM addPositionVM)
        {if (!ModelState.IsValid) { return View(addPositionVM); }
            Position position = new Position()
            {
                Name = addPositionVM.Name,
            };
            await _db.Positions.AddAsync(position);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult>Delete(int? Id)
        {
            Position position = await _db.Positions.FindAsync(Id);
            position.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? Id)
        {
            Position position = await _db.Positions.FindAsync(Id);
            position.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult>Update(int Id)
        {
            Position position = await _db.Positions.FindAsync(Id);
            UpdatePositionVM updatePositionVM = new UpdatePositionVM()
            {
                Id = position.Id,
                Name= position.Name
            };

            return View(updatePositionVM);
        }
        [HttpPost]
        public async Task<IActionResult>Update(UpdatePositionVM updatePositionVM)
        {
            if (!ModelState.IsValid) { return View(updatePositionVM); }
            Position oldposition= await _db.Positions.FindAsync(updatePositionVM.Id);

            oldposition.Name=updatePositionVM.Name;
        
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
