using ExpenseTracker.Api.DTOs;

namespace ExpenseTracker.Api.Services;

public interface IExpenseService
{
    Task<List<ExpenseResponseDto>> GetAllExpensesAsync(
        int userId,
        string? category,
        DateTime? fromDate,
        DateTime? toDate);

    Task<ExpenseResponseDto?> GetExpenseByIdAsync(int id, int userId);

    Task<ExpenseResponseDto> CreateExpenseAsync(int userId, ExpenseCreateDto dto);

    Task<ExpenseResponseDto?> UpdateExpenseAsync(
        int id,
        int userId,
        ExpenseUpdateDto dto);

    Task<bool> DeleteExpenseAsync(int id, int userId);

    Task<ExpenseSummaryDto> GetSummaryAsync(int userId);
}