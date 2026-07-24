using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarungKuPos.Data;
using WarungKuPos.Models;

namespace WarungKuPos.Controllers;

public class TransactionController : Controller
{
    private readonly AppDbContext _db;

    public TransactionController(AppDbContext db) => _db = db;

    // GET: /Transaction?date=2025-06-01 -> List Transaction page (Page 2)
    public IActionResult Index(DateTime? date)
    {
        IQueryable<Transaction> query = _db.Transactions
            .Include(t => t.Items)
            .OrderByDescending(t => t.Date);

        if (date.HasValue)
        {
            var day = date.Value.Date;
            var next = day.AddDays(1);
            query = query.Where(t => t.Date >= day && t.Date < next);
        }

        ViewBag.Date = date;
        return View(query.ToList());
    }
}
