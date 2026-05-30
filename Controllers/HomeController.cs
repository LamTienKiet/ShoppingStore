using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Project_CuoiKi.AppDB;
using Project_CuoiKi.Models;

namespace Project_CuoiKi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDBContext _db;

        public HomeController(ILogger<HomeController> logger, AppDBContext context)
        {
            this._db = context;
            _logger = logger;
        }

        public IActionResult Index()
        {

            List<Product> products = _db.Product.Take(3).ToList();
            return View(products);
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
