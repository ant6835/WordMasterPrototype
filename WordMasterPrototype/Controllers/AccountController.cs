using Microsoft.AspNetCore.Mvc;
using WordMasterPrototype.Data;
using WordMasterPrototype.Models;

namespace WordMasterPrototype.Controllers
{
    public class AccountController : Controller
    {
        private GameContext context;

        public AccountController(GameContext ctx)
        {
            context = ctx;
        }

        [HttpGet]
        public IActionResult Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return View("Index", new Account { AccountId = -1 });
            }

            Account? account = context.Accounts.FirstOrDefault(a => a.AccountId == userId);

            return View("Index", account);
        }

        [HttpPost]
        public IActionResult Login(Account account)
        {
            Account? user = context.Accounts
                .FirstOrDefault(a => a.Username == account.Username);
            if (user == null)
            {
                TempData["Error"] = "Invalid credentials.";
                return RedirectToAction("Index");
            }

            if (account.Password != user.Password)
            {
                TempData["Error"] = "Invalid credentials.";
                return RedirectToAction("Index");
            }

            HttpContext.Session.SetInt32("UserId", user.AccountId);

            TempData["Success"] = "Logged in successfully!";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CreateAccount(Account account)
        {
            Account? existing = context.Accounts
                .First(a => a.Username == account.Username);
            if (existing != null)
            {
                TempData["Error"] = "Account with username already exists.";
                return RedirectToAction("Index");
            }

            context.Accounts.Add(account);
            context.SaveChanges();

            HttpContext.Session.SetInt32("UserId", account.AccountId);

            TempData["Success"] = "Account created successfully!";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserId");
            TempData["Success"] = "Logged out successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Stats()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Index");
            }

            List<GameStats> stats = context.GameStats
                .Where(g => g.AccountId == userId)
                .ToList();

            return View("Stats", stats);
        }
    }
}
