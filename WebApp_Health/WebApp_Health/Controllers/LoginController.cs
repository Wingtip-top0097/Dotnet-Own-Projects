using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApp_Health.ViewModel;
using WebApp_Health.ViewModels;

namespace WebApp_Health.Controllers
{
    public class LoginController : Controller
    {
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<IdentityUser> signInManager;

        public LoginController(UserManager<IdentityUser> _userManager,SignInManager<IdentityUser> _signInManager)
        {
            this.userManager=_userManager;
            this.signInManager = _signInManager;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        //[HttpPost]
        //public async Task<IActionResult> Register(RegisterViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        //var user = new IdentityUser { UserName = model.Email, Email = model.Email };
        //        //var result= await userManager.CreateAsync(user, model.Password);
        //        //if (result.Succeeded)
        //        //{
        //        //    await signInManager.SignInAsync(user,isPersistent:false);
        //        //    return RedirectToAction("Index", "Home");
        //        //}
        //        //foreach (var error in result.Errors)
        //        //{
        //        //    ModelState.AddModelError("",error.Description);
        //        //}
        //    }
        //    return View(model);
        //}


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel loginViewModel)
        {
            return View();
        }
    }
}
