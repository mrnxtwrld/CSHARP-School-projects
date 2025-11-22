using ABCMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ABCMVC.Data;
using ABCMVC.Services;


public class CartController : Controller
{
    private readonly AppDbContext _context;
    private readonly TableStorageService _tableStorageService;

    public CartController(AppDbContext context, TableStorageService tableStorageService)
    {
        _context = context;
        _tableStorageService = tableStorageService;
    }

    // GET: /Cart
    public async Task<IActionResult> Index()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
            return RedirectToAction("Login", "Account");

        var cart = await GetOrCreateCart(int.Parse(userId));
        var cartItems = await _context.CartItems
            .Where(ci => ci.CartId == cart.Id)
            .Include(ci => ci.Cart)
            .ToListAsync();

        // Enhance cart items with product details from Table Storage
        var enhancedCartItems = new List<EnhancedCartItem>();
        foreach (var item in cartItems)
        {
            var product = await _tableStorageService.GetProductAsync(item.ProductId);
            enhancedCartItems.Add(new EnhancedCartItem
            {
                CartItem = item,
                ProductName = product?.Product_Name ?? "Unknown Product",
                Price = (decimal)(product?.Price ?? 0),
                ImageUrl = product?.ImageUrl

            });
            
        }


        return View(enhancedCartItems);
    }

    public class EnhancedCartItem
    {
        public CartItem CartItem { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public decimal Subtotal => Price * CartItem.Quantity;
    }

    // POST: /Cart/Add
    [HttpPost]
    public async Task<IActionResult> Add(string productId, int quantity = 1)
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
            return RedirectToAction("Login", "Account");

        var cart = await GetOrCreateCart(int.Parse(userId));

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(ci => ci.CartId == cart.Id && ci.ProductId == productId);

        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            var cartItem = new CartItem
            {
                CartId = cart.Id,
                ProductId = productId,
                Quantity = quantity
            };
            _context.CartItems.Add(cartItem);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    // POST: /Cart/Update
    [HttpPost]
    public async Task<IActionResult> Update(int cartItemId, int quantity)
    {
        var cartItem = await _context.CartItems.FindAsync(cartItemId);
        if (cartItem != null)
        {
            if (quantity <= 0)
            {
                _context.CartItems.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = quantity;
            }
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    // POST: /Cart/Remove
    [HttpPost]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var cartItem = await _context.CartItems.FindAsync(cartItemId);
        if (cartItem != null)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    // POST: /Cart/Checkout
    [HttpPost]
    public async Task<IActionResult> Checkout()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
            return RedirectToAction("Login", "Account");

        var cart = await GetOrCreateCart(int.Parse(userId));
        var cartItems = await _context.CartItems
            .Where(ci => ci.CartId == cart.Id)
            .ToListAsync();

        if (!cartItems.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index");
        }

        // Calculate total (you'll need to get product prices from your existing storage)
        decimal totalAmount = await CalculateTotal(cartItems);

        // Create order
        var order = new OrderSql
        {
            UserId = int.Parse(userId),
            TotalAmount = (double)totalAmount,
            Status = "Pending",
            CreatedAt = DateTime.Now
        };

        _context.Orders.Add(order);

        // Clear cart
        _context.CartItems.RemoveRange(cartItems);

        await _context.SaveChangesAsync();

        TempData["Success"] = "Order placed successfully!";
        return RedirectToAction("Index", "Home");
    }

    private async Task<Cart> GetOrCreateCart(int userId)
    {
        var cart = await _context.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();

            // Reload with items collection
            cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        return cart;
    }

    private async Task<decimal> CalculateTotal(List<CartItem> cartItems)
    {
        // This is a placeholder - you'll need to integrate with your existing product storage
        // For now, return a fixed amount or calculate based on your product data
        return 99.99m; // Example amount
    }
}