using System.ComponentModel.DataAnnotations;

namespace WarungKuPos.Models;

public class TransactionItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Item name is required.")]
    [StringLength(100)]
    public string ItemName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
    public decimal Price { get; set; }

    // Quantity * Price (computed server-side).
    public decimal Subtotal { get; set; }

    public int TransactionId { get; set; }
    public Transaction? Transaction { get; set; }
}
