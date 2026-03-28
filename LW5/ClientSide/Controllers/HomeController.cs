using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ClientSide.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;

        public HomeController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangeString(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                ViewBag.Result = "Введіть рядок!";
                return View("Index");
            }

            string apiUrl = $"https://localhost:7001/String?value={WebUtility.UrlEncode(input)}";

            try
            {
                var response = await _httpClient.GetAsync(apiUrl);
                if (response.IsSuccessStatusCode)
                {
                    ViewBag.Result = await response.Content.ReadAsStringAsync();
                }
                else
                {
                    ViewBag.Result = "Помилка сервера.";
                }
            }
            catch
            {
                ViewBag.Result = "Не вдалося підключитися до сервера. Переконайтеся, що ServerSide запущений!";
            }

            return View("Index");
        }
    }
}



