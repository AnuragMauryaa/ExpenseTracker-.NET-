using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly AppDbContext _context;

    public ExpenseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Expense>> GetAllAsync(
        int userId,
        string? category,
        DateTime? fromDate,
        DateTime? toDate)
    {
        IQueryable<Expense> query = _context.Expenses
            .AsNoTracking()
            .Where(expense => expense.UserId == userId);

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(expense =>
                expense.Category.ToLower() == category.ToLower());
        }

        if (fromDate.HasValue)
        {
            query = query.Where(expense =>
                expense.ExpenseDate.Date >= fromDate.Value.Date);
        }

        if (toDate.HasValue)
        {
            query = query.Where(expense =>
                expense.ExpenseDate.Date <= toDate.Value.Date);
        }

        return await query
            .OrderByDescending(expense => expense.ExpenseDate)
            .ToListAsync();
    }

    public async Task<Expense?> GetByIdAsync(int id, int userId)
    {
        return await _context.Expenses
            .FirstOrDefaultAsync(expense =>
                expense.Id == id && expense.UserId == userId);
    }

    public async Task<Expense> AddAsync(Expense expense)
    {
        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        return expense;
    }

    public async Task<Expense?> UpdateAsync(int userId, Expense expense)
    {
        Expense? existingExpense = await _context.Expenses
            .FirstOrDefaultAsync(existing =>
                existing.Id == expense.Id && existing.UserId == userId);

        if (existingExpense == null)
        {
            return null;
        }

        existingExpense.Title = expense.Title;
        existingExpense.Amount = expense.Amount;
        existingExpense.Category = expense.Category;
        existingExpense.ExpenseDate = expense.ExpenseDate;
        existingExpense.Notes = expense.Notes;
        existingExpense.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return existingExpense;
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        Expense? existingExpense = await _context.Expenses
            .FirstOrDefaultAsync(expense =>
                expense.Id == id && expense.UserId == userId);

        if (existingExpense == null)
        {
            return false;
        }

        _context.Expenses.Remove(existingExpense);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<decimal> GetTotalAmountAsync(int userId)
    {
        return await _context.Expenses
            .Where(expense => expense.UserId == userId)
            .SumAsync(expense => expense.Amount);
    }

    public async Task<Dictionary<string, decimal>> GetCategoryTotalsAsync(int userId)
    {
        return await _context.Expenses
            .Where(expense => expense.UserId == userId)
            .GroupBy(expense => expense.Category)
            .Select(group => new
            {
                Category = group.Key,
                Total = group.Sum(expense => expense.Amount)
            })
            .ToDictionaryAsync(item => item.Category, item => item.Total);
    }

    public async Task<int> GetTransactionsCountAsync(int userId)
    {
        return await _context.Expenses
            .CountAsync(expense => expense.UserId == userId);
    }
}