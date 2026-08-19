namespace FinanceApp.Models
{
	public class DashboardViewModel
	{
		public decimal TotalSpend { get; set; }
		public decimal ThisMonthSpend { get; set; }
		public decimal Last30DaysAverage { get; set; }
		public int ExpenseCount { get; set; }

		public List<CategoryTotal> CategoryTotals { get; set; } = new();
		public List<MonthlyTotal> MonthlyTotals { get; set; } = new();
	}

	public class CategoryTotal
	{
		public string Category { get; set; } = null!;
		public decimal Total { get; set; }
	}

	public class MonthlyTotal
	{
		public string Label { get; set; } = null!;
		public decimal Total { get; set; }
	}
}
