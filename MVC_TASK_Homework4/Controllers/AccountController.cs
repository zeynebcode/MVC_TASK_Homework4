using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_TASK_Homework4.Models;
using MVC_TASK_Homework4.ViewModels;

namespace MVC_TASK_Homework4.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(UserManager<AppUser> userManager,SignInManager<AppUser> signInManager,RoleManager<IdentityRole>roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Register(RegsiterVM regsiterVM)
        {if(!ModelState.IsValid)
            {
                return View();
            }
            AppUser user = new AppUser()
            {
                Name = regsiterVM.Name,
                SurName = regsiterVM.SurName,
                UserName = regsiterVM.UserName,
                Email = regsiterVM.Email,
            };
            var result = await _userManager.CreateAsync(user, regsiterVM.Password);
            if(!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty,error.Description);
                    return View(regsiterVM);
                }
            }
            await _userManager.AddToRoleAsync(user,"User");
            return RedirectToAction(nameof(Login));
        }
        public IActionResult Login ()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Login(LoginVM loginVM)
        {
            if (!ModelState.IsValid) { return View(loginVM); }
            AppUser? user=await _userManager.FindByEmailAsync(loginVM.Email);
            await _signInManager.PasswordSignInAsync(user, loginVM.Password,false,false);
            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public async Task<IActionResult>Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
        //public async Task<IActionResult>CreateRole()
        //{
        //    await _roleManager.CreateAsync(new IdentityRole("User"));
        //    await _roleManager.CreateAsync(new IdentityRole("Admin"));
        //    return Content("Created");
        //}
    }
}
