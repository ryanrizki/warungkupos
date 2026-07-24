using System.ComponentModel.DataAnnotations;

namespace WarungKuPos.Models;

public class Transaction
{
    public int Id { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "User login is required.")]
    [StringLength(100)]
    public string UserLogin { get; set; } = string.Empty;

    [StringLength(100)]
    public string CustomerName { get; set; } = "No Name";

    [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100.")]
    public decimal DiscountPercent { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Voucher cannot be negative.")]
    public decimal VoucherAmount { get; set; }

    // Sum of item subtotals (before discount/voucher).
    public decimal Total { get; set; }

    // Total - discount - voucher.
    public decimal GrandTotal { get; set; }

    [Required]
    [StringLength(20)]
    public string PaymentType { get; set; } = string.Empty;

    public List<TransactionItem> Items { get; set; } = new();
}
