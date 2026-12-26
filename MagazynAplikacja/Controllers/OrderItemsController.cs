
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MagazynAplikacja.Models;
using MagazynAplikacja.Data;

public class OrderItemsController : Controller
{
    private readonly ApplicationDbContext _context;

    public OrderItemsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ORDERITEMS
    public async Task<IActionResult> Index()
    {
        var orderItems = _context.OrderItems
            .Include(oi => oi.Order)
            .Include(oi => oi.Product);

        return View(await orderItems.ToListAsync());
    }

    private bool OrderItemExists(int? id)
    {
        return _context.OrderItems.Any(e => e.Id == id);
    }
}
