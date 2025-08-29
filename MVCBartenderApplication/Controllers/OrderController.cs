namespace MVCBartenderApplication;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCBartenderApplication.Models;
using System.Collections.Generic;
using System.Linq;

public class OrdersController : Controller
{
    private readonly BarContext _context;

    public OrdersController(BarContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Menu()
    {
        var cocktails = _context.Cocktails.ToList();
        return View(cocktails);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult PlaceOrder(int cocktailId, string customerName)
    {
        var order = new Order
        {
            CocktailId = cocktailId,
            CustomerName = customerName
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        return RedirectToAction("OrderConfirmation", new { id = order.Id });
    }

    public IActionResult OrderConfirmation(int id)
    {
        var order = _context.Orders.Include(o => o.Cocktail).FirstOrDefault(o => o.Id == id);
        return View(order);
    }

    public IActionResult Queue()
    {
        var orders = _context.Orders.Include(o => o.Cocktail).ToList();
        return View(orders);
    }

    [HttpPost]
    public IActionResult UpdateStatus(int id, string status)
    {
        var order = _context.Orders.FirstOrDefault(o => o.Id == id);
        if (order != null)
        {
            order.Status = status;
            _context.SaveChanges();
        }
        return RedirectToAction("Queue");
    }

    [HttpPost]
    public IActionResult DeleteOrder(int id)
    {
        var order = _context.Orders.FirstOrDefault(o => o.Id == id);
        if (order != null)
        {
            _context.Orders.Remove(order);
            _context.SaveChanges();
        }
        return RedirectToAction("Queue");
    }
}
