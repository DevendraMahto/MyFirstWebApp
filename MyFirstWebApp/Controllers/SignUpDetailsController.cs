using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstWebApp.Models; // ✅ Make sure SignUpDetails is inside this namespace

namespace MyFirstWebApp.Controllers
{
    public class SignUpDetailsController : Controller
    {

        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

           
            public DbSet<SignUpDetails> SignUpDetails { get; set; }
        }

        private readonly AppDbContext _context;

        public SignUpDetailsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult SignUp() => View();

        [HttpPost]
        public IActionResult SignupPO(SignUpDetails model)
        {
            if (ModelState.IsValid)
            {
                _context.SignUpDetails.Add(model);   // ✅ Use correct DbSet name
                _context.SaveChanges();
                return RedirectToAction("Success");
            }

            return View(model);
        }
    }

    
}
