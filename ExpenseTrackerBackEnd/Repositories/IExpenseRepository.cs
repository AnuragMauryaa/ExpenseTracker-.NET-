using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Repositories;

public interface IExpenseRepository
{
    Task<List<Expense>> GetAllAsync(
        int userId,
        string? category,
        DateTime? fromDate,
        DateTime? toDate);

    Task<Expense?> GetByIdAsync(int id, int userId);

    Task<Expense> AddAsync(Expense expense);

    Task<Expense?> UpdateAsync(int userId, Expense expense);

    Task<bool> DeleteAsync(int id, int userId);

    Task<decimal> GetTotalAmountAsync(int userId);

    Task<Dictionary<string, decimal>> GetCategoryTotalsAsync(int userId);

    Task<int> GetTransactionsCountAsync(int userId);
}