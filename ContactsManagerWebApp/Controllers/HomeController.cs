using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using ContactsManager.DAL;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        ContactsManagerDB _db;
        public HomeController(ILogger<HomeController> logger, ContactsManagerDB db)
        {
            _logger = logger;
            _db = db;
        }

        public IActionResult Index()
        {
            var persons = _db.Persons
                .Include(c=>c.Contacts)
                .ToList();
            return View(persons);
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
