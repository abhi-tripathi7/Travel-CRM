using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartialView.Models;
using System.Diagnostics;

namespace PartialView.Controllers
{
    public class HomeController : Controller
    {
        private readonly BookingContext context;
        private readonly LoginCredentialContext _context;

        public LoginCredentialContext Context { get; }

        public HomeController(BookingContext context , LoginCredentialContext _context)
        {
            this.context = context;
            this._context = _context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Product()
        {
            List<Product> products = new List<Product>()
            {
                new Product {Id = 1 , Name="Abhishek Mani" , Description="Bhutan" , Price=10000 , Image="~/images/1..jpg"},
                new Product {Id = 2 , Name="Abhi Tripathi" , Description="UK" , Price=50000 , Image="~/images/2.jpg"},
                new Product {Id = 3 , Name="Amit Shukla" , Description="US" , Price=70000 , Image="~/images/amit_p.jpg"},
                new Product {Id = 4 , Name="Ayush Mani" , Description="Canada" , Price=89000 , Image="~/images/3.jpg"},
                new Product {Id = 5 , Name="Aryan & Abhi" , Description="India" , Price=1009000 , Image="~/images/4.jpg"},
                new Product {Id = 6 , Name="DM & Abhi" , Description="China" , Price=2000 , Image="~/images/5.jpg"}
            };
            return View(products);
        }

        public IActionResult About()
        {
            //ViewBag.Email = HttpContext.Session.GetString("UserStr").ToString();
            List<Product> products = new List<Product>()
            {
                new Product {Id = 1 , Name="Abhishek Mani" , Description="Bhutan" , Price=10000 , Image="~/images/1..jpg"},
                new Product {Id = 2 , Name="Abhi Tripathi" , Description="UK" , Price=50000 , Image="~/images/2.jpg"},
                new Product {Id = 3 , Name="Amit Shukla" , Description="US" , Price=70000 , Image="~/images/amit_p.jpg"},
                new Product {Id = 4 , Name="Ayush Mani" , Description="Canada" , Price=89000 , Image="~/images/3.jpg"},
                new Product {Id = 5 , Name="Aryan & Abhi" , Description="India" , Price=1009000 , Image="~/images/4.jpg"},
                new Product {Id = 6 , Name="DM & Abhi" , Description="China" , Price=2000 , Image="~/images/5.jpg"}
            };
            
            return View(products);
            
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Booking()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Booking(Booking booking)
        {
            if (ModelState.IsValid)
            {
                await context.Bookings.AddAsync(booking);
                await context.SaveChangesAsync();
                return RedirectToAction("About");
            }
            return View(booking);
        }

        public async Task<IActionResult> BookingShows()
        {
            
            return View(await context.Bookings.ToListAsync());
        }

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginDb login)
        {
            var myuser = _context.LoginDbs.Where(x => x.Email == login.Email && x.Password == login.Password).FirstOrDefault();
            if (myuser != null)
            {
                TempData["Email"] = "Hello , " + myuser.Email;
                return RedirectToAction("About");
            }
            else
            {
                ViewBag.Message = "Login failed";
            }
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(LoginDb user)
        {
            if (ModelState.IsValid)
            {
                await _context.LoginDbs.AddAsync(user);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Registered Sucessfully";
                return RedirectToAction("About", "Home");
            }
            return View();
        }

        public IActionResult ContactUs()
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
