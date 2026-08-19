using System.Globalization;
using System.Text;
using FinanceApp.Data;
using FinanceApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Controllers
{
	[Authorize]
	public class ReportsController : Controller
	{
		private readonly FinanceAppContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public ReportsController(FinanceAppContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		public async Task<IActionResult> Index(DateTime? from, DateTime? to, string? category)
		{
			var userId = _userManager.GetUserId(User)!;
			var query = _context.Expenses.Where(e => e.UserId == userId);

			if (from.HasValue)
			{
				query = query.Where(e => e.Date >= from.Value);
			}
			if (to.HasValue)
			{
				query = query.Where(e => e.Date <= to.Value.Date.AddDays(1));
			}
			if (!string.IsNullOrWhiteSpace(category))
			{
				query = query.Where(e => e.Category == category);
			}

			var expenses = await query.OrderByDescending(e => e.Date).ToListAsync();

			ViewData["Categories"] = await _context.Expenses
				.Where(e => e.UserId == userId)
				.Select(e => e.Category)
				.Distinct()
				.OrderBy(c => c)
				.ToListAsync();

			ViewData["From"] = from;
			ViewData["To"] = to;
			ViewData["CategoryFilter"] = category;
			ViewData["Total"] = expenses.Sum(e => e.Amount);
			ViewData["Filtered"] = from.HasValue || to.HasValue || !string.IsNullOrWhiteSpace(category);

			return View(expenses);
		}

		public async Task<IActionResult> ExportCsv(DateTime? from, DateTime? to, string? category)
		{
			var userId = _userManager.GetUserId(User)!;
			var query = _context.Expenses.Where(e => e.UserId == userId);

			if (from.HasValue)
			{
				query = query.Where(e => e.Date >= from.Value);
			}
			if (to.HasValue)
			{
				query = query.Where(e => e.Date <= to.Value.Date.AddDays(1));
			}
			if (!string.IsNullOrWhiteSpace(category))
			{
				query = query.Where(e => e.Category == category);
			}

			var expenses = await query.OrderByDescending(e => e.Date).ToListAsync();

			var sb = new StringBuilder();
			sb.AppendLine("Date,Description,Category,Amount");
			foreach (var e in expenses)
			{
				sb.AppendLine(string.Join(",",
					e.Date?.ToString("yyyy-MM-dd"),
					CsvField(e.Description),
					CsvField(e.Category),
					e.Amount.ToString(CultureInfo.InvariantCulture)));
			}

			var bytes = Encoding.UTF8.GetBytes(sb.ToString());
			return File(bytes, "text/csv", $"expenses-{DateTime.Now:yyyyMMdd}.csv");
		}

		private static string CsvField(string value) =>
			value.Contains(',') || value.Contains('"') || value.Contains('\n')
				? $"\"{value.Replace("\"", "\"\"")}\""
				: value;
	}
}
