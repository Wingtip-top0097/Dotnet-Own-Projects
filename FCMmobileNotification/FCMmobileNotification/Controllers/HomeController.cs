using FCMmobileNotification.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;

namespace FCMmobileNotification.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            sendNotification();
            return View();
        }

        private async void sendNotification()
        {
            FirebaseModel firebaseModel = new FirebaseModel();
            firebaseModel.Data = new NotificationModel();
            firebaseModel.To = "Android Device Token";
            firebaseModel.Data.Body = "Test Notificaton";
            var serverKey = "Enter your firebase server key";
            var authorizationServerKey = string.Format("key={0}", serverKey);
            HttpRequestMessage httpRequest = null;
            HttpClient httpClient = null;

            var jsonBody = JsonConvert.SerializeObject(firebaseModel);


            httpRequest = new HttpRequestMessage(HttpMethod.Post, "https://fcm.googleapis.com/fcm/send");
            httpRequest.Headers.TryAddWithoutValidation("Authorization", authorizationServerKey);
            httpRequest.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            httpClient = new HttpClient();
            var result = await httpClient.SendAsync(httpRequest);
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