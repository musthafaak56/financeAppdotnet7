using System;
using System.ComponentModel.DataAnnotations;

namespace FinanceApp.Models
{
	public class ExpenseFormViewModel
	{
		[Required]
		public string Description { get; set; } = null!;

		[Required]
		[Range(0.01, double.MaxValue, ErrorMessage = "Amount needs to be more than 0")]
		public decimal Amount { get; set; }

		[Required]
		public string Category { get; set; } = null!;

		public DateTime? Date { get; set; }
	}
}
