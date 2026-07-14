using ExpenseTracker.Api.DTOs;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpenseTracker.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpensesController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ExpenseResponseDto>>> GetAllExpenses(
        [FromQuery] string? category,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        int userId = GetCurrentUserId();

        List<ExpenseResponseDto> expenses =
            await _expenseService.GetAllExpensesAsync(
                userId,
                category,
                fromDate,
                toDate);

        return Ok(expenses);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExpenseResponseDto>> GetExpenseById(int id)
    {
        int userId = GetCurrentUserId();

        ExpenseResponseDto? expense =
            await _expenseService.GetExpenseByIdAsync(id, userId);

        if (expense == null)
        {
            return NotFound(new
            {
                message = $"Expense with id {id} was not found."
            });
        }

        return Ok(expense);
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseResponseDto>> CreateExpense(
        ExpenseCreateDto dto)
    {
        int userId = GetCurrentUserId();

        ExpenseResponseDto createdExpense =
            await _expenseService.CreateExpenseAsync(userId, dto);

        return CreatedAtAction(
            nameof(GetExpenseById),
            new { id = createdExpense.Id },
            createdExpense
        );
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ExpenseResponseDto>> UpdateExpense(
        int id,
        ExpenseUpdateDto dto)
    {
        int userId = GetCurrentUserId();

        ExpenseResponseDto? updatedExpense =
            await _expenseService.UpdateExpenseAsync(id, userId, dto);

        if (updatedExpense == null)
        {
            return NotFound(new
            {
                message = $"Expense with id {id} was not found."
            });
        }

        return Ok(updatedExpense);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteExpense(int id)
    {
        int userId = GetCurrentUserId();

        bool isDeleted = await _expenseService.DeleteExpenseAsync(id, userId);

        if (!isDeleted)
        {
            return NotFound(new
            {
                message = $"Expense with id {id} was not found."
            });
        }

        return NoContent();
    }

    [HttpGet("summary")]
    public async Task<ActionResult<ExpenseSummaryDto>> GetSummary()
    {
        int userId = GetCurrentUserId();

        ExpenseSummaryDto summary = await _expenseService.GetSummaryAsync(userId);

        return Ok(summary);
    }

    private int GetCurrentUserId()
    {
        string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userIdValue))
        {
            throw new UnauthorizedAccessException("User id was not found in token.");
        }

        return int.Parse(userIdValue);
    }
}