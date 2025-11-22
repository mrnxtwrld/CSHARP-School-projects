using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ABCMVC.Data;
using ABCMVC.Models;

public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Admin/Orders
    public async Task<IActionResult> Orders()
    {
        // Check if user is admin
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Login", "Account");

        var orders = await _context.Orders
            .Include(o => o.User)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return View(orders);
    }

    // POST: /Admin/UpdateOrderStatus
    [HttpPost]
    public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Login", "Account");

        var order = await _context.Orders.FindAsync(orderId);
        if (order != null)
        {
            order.Status = status;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Order status updated successfully!";
        }

        return RedirectToAction("Orders");
    }
}