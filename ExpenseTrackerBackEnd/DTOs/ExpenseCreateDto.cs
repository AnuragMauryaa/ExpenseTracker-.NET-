using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Api.DTOs;

public class ExpenseCreateDto
{
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    public DateTime ExpenseDate { get; set; } = DateTime.Today;

    [MaxLength(300)]
    public string? Notes { get; set; }
}