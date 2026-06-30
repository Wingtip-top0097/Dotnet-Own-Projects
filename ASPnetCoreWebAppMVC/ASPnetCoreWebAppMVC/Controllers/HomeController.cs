using ASPnetCoreWebAppMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ASPnetCoreWebAppMVC.Controllers
{
    [Route("Home")]
    //   [Route("[controller]/[action]")] // by defining this, we can easly use the routing for all actions method, without defiening the action name in route  at the top of the action.
    // in this case if we write the controller name only then we have a issue , so resolving that we have to specify the route like this '[Route("~/index")]' at the top of the action
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        //  WE HAVE TO DEFIEN ATLEAST ONE ROUTING (Conventional,Attribute)
        // we can call this method by defiening these routing.
        //[Route("")] // default attribute route when we not define the route  at the top of the controller
        // [Route("Home")]
        // [Route("Home/Indexxx")]
        [Route("~/")] // this follow roote when we define the route at the top of the controller
        [Route("indexxx")]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
        [Route("Details/{id}")]  // if you will not intilize the parameter as it is required then it will not reach to the page
        //[Route("Details/{id?}")]  // parameter is optinal
        public int Dtls(int id)
        {
            return id;
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}