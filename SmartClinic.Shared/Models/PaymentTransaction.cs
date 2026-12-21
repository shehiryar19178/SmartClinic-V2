using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartClinic.Shared.Models;

public class PaymentTransaction
{
    [Key]
    public int TransactionId { get; set; }

    public int UserId { get; set; }
    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    [Required]
    public string PlanName { get; set; } = "Pro";

    public decimal AmountUsd { get; set; }
    public string Currency { get; set; } = "USD";
    public string Provider { get; set; } = "Stripe"; // "Stripe" or "Stripe (Sandbox Demo)"
    public string ProviderSessionId { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // "Pending", "Paid", "Failed"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
}
