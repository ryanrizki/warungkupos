using Microsoft.AspNetCore.Mvc;
using WarungKuPos.Data;
using WarungKuPos.Models;

namespace WarungKuPos.Controllers;

public class PosController : Controller
{
    private readonly AppDbContext _db;

    public PosController(AppDbContext db) => _db = db;

    // GET: /Pos  -> Point Of Sale page (Page 1)
    public IActionResult Index() => View();

    // POST: /Pos/Create  -> save a transaction (Cash / Non Cash payment)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([FromBody] CreateTransactionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(kv => kv.Value!.Errors.Count > 0)
                .SelectMany(kv => kv.Value!.Errors.Select(e => e.ErrorMessage))
                .ToList();
            return BadRequest(new { success = false, errors });
        }

        // Recompute all money on the server — never trust client-sent totals.
        var transaction = new Transaction
        {
            Date = DateTime.Now,
            UserLogin = model.UserLogin.Trim(),
            CustomerName = string.IsNullOrWhiteSpace(model.CustomerName) ? "No Name" : model.CustomerName.Trim(),
            DiscountPercent = model.DiscountPercent,
            VoucherAmount = model.VoucherAmount,
            PaymentType = model.PaymentType,
            Items = model.Items.Select(i => new TransactionItem
            {
                ItemName = i.ItemName.Trim(),
                Quantity = i.Quantity,
                Price = i.Price,
                Subtotal = i.Quantity * i.Price
            }).ToList()
        };

        transaction.Total = transaction.Items.Sum(i => i.Subtotal);
        var discountAmount = Math.Round(transaction.Total * transaction.DiscountPercent / 100m, 2);
        transaction.GrandTotal = transaction.Total - discountAmount - transaction.VoucherAmount;

        if (transaction.GrandTotal < 0)
        {
            return BadRequest(new { success = false, errors = new[] { "Grand total cannot be negative. Reduce discount or voucher." } });
        }

        _db.Transactions.Add(transaction);
        _db.SaveChanges();

        return Ok(new
        {
            success = true,
            id = transaction.Id,
            grandTotal = transaction.GrandTotal,
            message = $"{transaction.PaymentType} payment saved. Grand total {transaction.GrandTotal:N0}."
        });
    }
}
