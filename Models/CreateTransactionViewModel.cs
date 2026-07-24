using System.ComponentModel.DataAnnotations;

namespace WarungKuPos.Models;

// Payload posted from the POS page when a payment button is clicked.
public class CreateTransactionViewModel
{
    [Required(ErrorMessage = "User login is required.")]
    [StringLength(100)]
    public string UserLogin { get; set; } = string.Empty;

    [StringLength(100)]
    public string CustomerName { get; set; } = "No Name";

    [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100.")]
    public decimal DiscountPercent { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Voucher cannot be negative.")]
    public decimal VoucherAmount { get; set; }

    [Required(ErrorMessage = "Payment type is required.")]
    [RegularExpression("Cash|Non Cash", ErrorMessage = "Invalid payment type.")]
    public string PaymentType { get; set; } = string.Empty;

    [MinLength(1, ErrorMessage = "Add at least one item before payment.")]
    public List<CreateTransactionItemViewModel> Items { get; set; } = new();
}

public class CreateTransactionItemViewModel
{
    [Required(ErrorMessage = "Item name is required.")]
    [StringLength(100)]
    public string ItemName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
    public decimal Price { get; set; }
}
