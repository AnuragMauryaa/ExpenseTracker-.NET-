namespace ExpenseTracker.Api.DTOs;

public class ExpenseSummaryDto
{
    public decimal TotalAmount { get; set; }

    public int TotalTransactions { get; set; }

    public Dictionary<string, decimal> CategoryTotals { get; set; } = new();
}
