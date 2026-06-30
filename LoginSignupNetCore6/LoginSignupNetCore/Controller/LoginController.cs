using Microsoft.AspNetCore.Mvc;

namespace LoginSignupNetCore.Controller
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
