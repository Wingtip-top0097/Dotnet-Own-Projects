using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SessionMVC.Models;
using System.Diagnostics;

namespace SessionMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpContextAccessor _context;

        public HomeController(IHttpContextAccessor context)
        {
            _context = context;
        }
        const string SessionName = "_Name";
        const string SessionAge = "_Age";
        public IActionResult Index()
        {
            _context.HttpContext.Session.SetString(SessionName,"Khushboo");
            _context.HttpContext.Session.SetInt32(SessionAge,24);
            
            ViewBag.Name= HttpContext.Session.GetString(SessionName);
            ViewBag.Age =HttpContext.Session.GetInt32(SessionAge);
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult About()
        {
            ViewBag.Name = _context.HttpContext.Session.GetString(SessionName);
            ViewBag.Age = _context.HttpContext.Session.GetInt32(SessionAge);
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}