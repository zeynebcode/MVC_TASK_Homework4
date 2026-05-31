using Microsoft.AspNetCore.Mvc;

namespace MVC_TASK_Homework4.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
