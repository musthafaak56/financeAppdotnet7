using System.Diagnostics;
using FinanceApp.Data;
using FinanceApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly FinanceAppContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<HomeController> _logger;

    public HomeController(FinanceAppContext context, UserManager<ApplicationUser> userManager, ILogger<HomeController> logger)
    {
        _context = context;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var now = DateTime.Now;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var monthEnd = monthStart.AddMonths(1);
        var windowStart = monthStart.AddMonths(-5);

        var expenses = await _context.Expenses
            .Where(e => e.UserId == userId)
            .Select(e => new { e.Amount, e.Category, e.Date })
            .ToListAsync();

        var vm = new DashboardViewModel
        {
            TotalSpend = expenses.Sum(e => e.Amount),
            ThisMonthSpend = expenses.Where(e => e.Date >= monthStart && e.Date < monthEnd).Sum(e => e.Amount),
            Last30DaysAverage = expenses.Where(e => e.Date >= now.AddDays(-30)).Sum(e => e.Amount) / 30m,
            ExpenseCount = expenses.Count,
            CategoryTotals = expenses
                .GroupBy(e => e.Category)
                .Select(g => new CategoryTotal { Category = g.Key, Total = g.Sum(e => e.Amount) })
                .OrderByDescending(x => x.Total)
                .ToList(),
            MonthlyTotals = Enumerable.Range(0, 6)
                .Select(i => monthStart.AddMonths(-5 + i))
                .Select(m => new MonthlyTotal
                {
                    Label = m.ToString("MMM"),
                    Total = expenses.Where(e => e.Date >= m && e.Date < m.AddMonths(1)).Sum(e => e.Amount)
                })
                .ToList()
        };

        return View(vm);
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
