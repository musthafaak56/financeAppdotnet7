using FinanceApp.Data;
using FinanceApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Controllers
{
	[Authorize]
	public class ExpensesController : Controller
	{
		private readonly FinanceAppContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public ExpensesController(FinanceAppContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		private string CurrentUserId =>
			_userManager.GetUserId(User) ?? throw new InvalidOperationException("User is not authenticated.");

		public async Task<IActionResult> Index(string? search, string? category, DateTime? from, DateTime? to)
		{
			var userId = CurrentUserId;
			var query = _context.Expenses.Where(e => e.UserId == userId);

			if (!string.IsNullOrWhiteSpace(search))
			{
				var term = search.Trim();
				query = query.Where(e => e.Description.Contains(term) || e.Category.Contains(term));
			}
			if (!string.IsNullOrWhiteSpace(category))
			{
				query = query.Where(e => e.Category == category);
			}
			if (from.HasValue)
			{
				query = query.Where(e => e.Date >= from.Value);
			}
			if (to.HasValue)
			{
				query = query.Where(e => e.Date <= to.Value.Date.AddDays(1));
			}

			var expenses = await query.OrderByDescending(e => e.Date).ToListAsync();

			ViewData["Categories"] = await _context.Expenses
				.Where(e => e.UserId == userId)
				.Select(e => e.Category)
				.Distinct()
				.OrderBy(c => c)
				.ToListAsync();

			ViewData["Search"] = search;
			ViewData["CategoryFilter"] = category;
			ViewData["From"] = from;
			ViewData["To"] = to;
			ViewData["Total"] = expenses.Sum(e => e.Amount);

			return View(expenses);
		}

		public async Task<IActionResult> Create()
		{
			await PopulateCategoriesAsync();
			return View(new ExpenseFormViewModel());
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(ExpenseFormViewModel model)
		{
			if (ModelState.IsValid)
			{
				var expense = new Expense
				{
					Description = model.Description,
					Amount = model.Amount,
					Category = model.Category,
					Date = model.Date ?? DateTime.Now,
					UserId = CurrentUserId
				};
				_context.Add(expense);
				await _context.SaveChangesAsync();
				return RedirectToAction(nameof(Index));
			}
			await PopulateCategoriesAsync();
			return View(model);
		}

		public async Task<IActionResult> Edit(int? id)
		{
			var expense = await FindOwnedExpenseAsync(id);
			if (expense == null)
			{
				return NotFound();
			}
			var model = new ExpenseFormViewModel
			{
				Description = expense.Description,
				Amount = expense.Amount,
				Category = expense.Category,
				Date = expense.Date
			};
			await PopulateCategoriesAsync();
			return View(model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, ExpenseFormViewModel model)
		{
			var existing = await FindOwnedExpenseAsync(id);
			if (existing == null)
			{
				return NotFound();
			}

			if (ModelState.IsValid)
			{
				existing.Description = model.Description;
				existing.Amount = model.Amount;
				existing.Category = model.Category;
				existing.Date = model.Date ?? DateTime.Now;
				await _context.SaveChangesAsync();
				return RedirectToAction(nameof(Index));
			}
			await PopulateCategoriesAsync();
			return View(model);
		}

		public async Task<IActionResult> Delete(int? id)
		{
			var expense = await FindOwnedExpenseAsync(id);
			if (expense == null)
			{
				return NotFound();
			}
			return View(expense);
		}

		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var expense = await FindOwnedExpenseAsync(id);
			if (expense == null)
			{
				return NotFound();
			}
			_context.Remove(expense);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}

		private async Task<Expense?> FindOwnedExpenseAsync(int? id)
		{
			if (id == null)
			{
				return null;
			}
			var userId = CurrentUserId;
			return await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
		}

		private async Task PopulateCategoriesAsync()
		{
			ViewData["Categories"] = await _context.Expenses
				.Where(e => e.UserId == CurrentUserId)
				.Select(e => e.Category)
				.Distinct()
				.OrderBy(c => c)
				.ToListAsync();
		}
	}
}