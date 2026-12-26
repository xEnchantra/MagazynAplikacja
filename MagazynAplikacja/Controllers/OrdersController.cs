
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MagazynAplikacja.Models;
using MagazynAplikacja.Data;

public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;

    public OrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ORDERS
    public async Task<IActionResult> Index()
    {
        var orders = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .ToListAsync();

        return View(orders);
    }

    // GET: ORDERS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(m => m.Id == id);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    // GET: ORDERS/Create
    public async Task<IActionResult> Create()
    {
        var vm = new OrderCreateViewModel
        {
            Products = await _context.Products
                .Select(p => new OrderProductItemViewModel
                {
                    ProductId = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity
                })
                .ToListAsync()
        };

        return View(vm);
    }

    // POST: ORDERS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderCreateViewModel vm)
    {
        var chosen = vm.Products.Where(p => p.Selected && p.Quantity > 0).ToList();
        if (!chosen.Any())
        {
            ModelState.AddModelError("", "Wybierz co najmniej jeden produkt.");
            return View(vm);
        }

        var order = new Order
        {
            CustomerName = vm.CustomerName,
            OrderDate = DateTime.Now,
            OrderItems = new List<OrderItem>()
        };

        foreach (var item in chosen)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product == null) continue;

            product.StockQuantity -= item.Quantity;
            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity
            });

        }
        _context.Add(order);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: ORDERS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        var products = await _context.Products.ToListAsync();

        var vm = new OrderCreateViewModel
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            Products = products.Select(p =>
            {
                var existing = order.OrderItems.FirstOrDefault(oi => oi.ProductId == p.Id);
                return new OrderProductItemViewModel
                {
                    ProductId = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    Selected = existing != null,
                    Quantity = existing?.Quantity ?? 1
                };
            }).ToList()
        };

        return View(vm);
    }

    // POST: ORDERS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OrderCreateViewModel vm)
    {
        if (id != vm.Id) return NotFound();

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        var chosen = vm.Products.Where(p => p.Selected && p.Quantity > 0).ToList();
        if (!chosen.Any())
        {
            ModelState.AddModelError("", "Wybierz przynajmniej jeden produkt.");
            return View(vm);
        }

        foreach (var oldItem in order.OrderItems)
        {
            var oldProduct = await _context.Products.FindAsync(oldItem.ProductId);
            if (oldProduct != null)
            {
                oldProduct.StockQuantity += oldItem.Quantity;
            }
        }

        _context.OrderItems.RemoveRange(order.OrderItems);
        order.CustomerName = vm.CustomerName;
        order.OrderItems = new List<OrderItem>();

        foreach (var item in chosen)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product == null) continue;

            if (product.StockQuantity < item.Quantity)
            {
                ModelState.AddModelError("", $"Za mało towaru: {product.Name}.");
                return View(vm);
            }

            product.StockQuantity -= item.Quantity;
            order.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Quantity = item.Quantity
            });
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: ORDERS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(m => m.Id == id);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    // POST: ORDERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        foreach (var item in order.OrderItems)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product != null)
            {
                product.StockQuantity += item.Quantity;
            }
        }

        _context.OrderItems.RemoveRange(order.OrderItems);
        _context.Orders.Remove(order);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool OrderExists(int? id)
    {
        return _context.Orders.Any(e => e.Id == id);
    }
}
