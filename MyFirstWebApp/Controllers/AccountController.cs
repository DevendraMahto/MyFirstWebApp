using Microsoft.AspNetCore.Mvc;
using MyFirstWebApp.Models;
using System;
using Microsoft.EntityFrameworkCore;
namespace MyFirstWebApp.Controllers
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Users> Users { get; set; }
    }

    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Users model)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(model);
                _context.SaveChanges();        

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Please enter valid data.";
            return View();
        }
    }
}
