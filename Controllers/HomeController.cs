using ExpenseTracker.Data;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace ExpenseTracker.Controllers
{
    [Authorize] // 🔐 LOGIN REQUIRED
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            ViewBag.TotalExpense = _context.Expenses
                .Where(e => e.UserId == userId)
                .Select(e => e.Amount)
                .Sum();

            ViewBag.TodayExpense = _context.Expenses
                .Where(e => e.UserId == userId &&
                            e.Date >= today &&
                            e.Date < tomorrow)
                .Select(e => e.Amount)
                .Sum();

            ViewBag.CategoryCount = _context.Categories.Count();

            return View();
        }

        [AllowAnonymous] // 👈 Privacy can stay public
        public IActionResult Privacy()
        {
            return View();
        }
    }
}
