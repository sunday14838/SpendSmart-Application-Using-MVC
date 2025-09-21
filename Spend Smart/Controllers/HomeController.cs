using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Spend_Smart.Models;
using Spend_Smart.Models.NewFolder;

namespace Spend_Smart.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SpendSmartDbContext spendSmartDbContext;

        public HomeController(ILogger<HomeController> logger, SpendSmartDbContext spendSmartDbContext)
        {
            _logger = logger;
            this.spendSmartDbContext = spendSmartDbContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Expenses()
        {
            var allExpenses = spendSmartDbContext.Expenses.ToList();
            var totalExpenses = allExpenses.Sum(x => x.Value);
            ViewBag.Expenses = totalExpenses;
            return View(allExpenses);
        }
        public IActionResult CreateEditExpense(int? id)
        {
            if (id != null)
            {
                var expenseInDb = spendSmartDbContext.Expenses.SingleOrDefault(expense => expense.Id == id);
                return View(expenseInDb);
            }
            return View();
        }

        public IActionResult DeleteExpense(int id)
        {
            var expenseInDb = spendSmartDbContext.Expenses.SingleOrDefault(x => x.Id == id);
            spendSmartDbContext.Expenses.Remove(expenseInDb);
            spendSmartDbContext.SaveChanges();
            return RedirectToAction("Expenses");
        }
        public IActionResult CreateEditExpenseForm(Expense expense)
        {
            if (expense.Id == 0)
            {
                spendSmartDbContext.Expenses.Add(expense);
            }
            else
            {
                spendSmartDbContext.Expenses.Update(expense);
            }
            spendSmartDbContext.SaveChanges();
            return RedirectToAction("Expenses");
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
