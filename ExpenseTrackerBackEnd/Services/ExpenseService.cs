using ExpenseTracker.Api.DTOs;
using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Repositories;

namespace ExpenseTracker.Api.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepository;

    public ExpenseService(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async Task<List<ExpenseResponseDto>> GetAllExpensesAsync(
        int userId,
        string? category,
        DateTime? fromDate,
        DateTime? toDate)
    {
        List<Expense> expenses =
            await _expenseRepository.GetAllAsync(userId, category, fromDate, toDate);

        return expenses.Select(MapToResponseDto).ToList();
    }

    public async Task<ExpenseResponseDto?> GetExpenseByIdAsync(int id, int userId)
    {
        Expense? expense = await _expenseRepository.GetByIdAsync(id, userId);

        if (expense == null)
        {
            return null;
        }

        return MapToResponseDto(expense);
    }

    public async Task<ExpenseResponseDto> CreateExpenseAsync(
        int userId,
        ExpenseCreateDto dto)
    {
        Expense expense = new Expense
        {
            Title = dto.Title.Trim(),
            Amount = dto.Amount,
            Category = dto.Category.Trim(),
            ExpenseDate = dto.ExpenseDate,
            Notes = dto.Notes?.Trim(),
            CreatedAt = DateTime.UtcNow,
            UserId = userId
        };

        Expense createdExpense = await _expenseRepository.AddAsync(expense);

        return MapToResponseDto(createdExpense);
    }

    public async Task<ExpenseResponseDto?> UpdateExpenseAsync(
        int id,
        int userId,
        ExpenseUpdateDto dto)
    {
        Expense expense = new Expense
        {
            Id = id,
            Title = dto.Title.Trim(),
            Amount = dto.Amount,
            Category = dto.Category.Trim(),
            ExpenseDate = dto.ExpenseDate,
            Notes = dto.Notes?.Trim()
        };

        Expense? updatedExpense =
            await _expenseRepository.UpdateAsync(userId, expense);

        if (updatedExpense == null)
        {
            return null;
        }

        return MapToResponseDto(updatedExpense);
    }

    public async Task<bool> DeleteExpenseAsync(int id, int userId)
    {
        return await _expenseRepository.DeleteAsync(id, userId);
    }

    public async Task<ExpenseSummaryDto> GetSummaryAsync(int userId)
    {
        decimal totalAmount = await _expenseRepository.GetTotalAmountAsync(userId);

        Dictionary<string, decimal> categoryTotals =
            await _expenseRepository.GetCategoryTotalsAsync(userId);

        int totalTransactions =
            await _expenseRepository.GetTransactionsCountAsync(userId);

        return new ExpenseSummaryDto
        {
            TotalAmount = totalAmount,
            TotalTransactions = totalTransactions,
            CategoryTotals = categoryTotals
        };
    }

    private static ExpenseResponseDto MapToResponseDto(Expense expense)
    {
        return new ExpenseResponseDto
        {
            Id = expense.Id,
            Title = expense.Title,
            Amount = expense.Amount,
            Category = expense.Category,
            ExpenseDate = expense.ExpenseDate,
            Notes = expense.Notes,
            CreatedAt = expense.CreatedAt,
            UpdatedAt = expense.UpdatedAt
        };
    }
}