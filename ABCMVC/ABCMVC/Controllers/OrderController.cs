using ABCMVC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using ABCMVC.Models.TableStorage;

namespace ABCMVC.Controllers
{
    public class OrderController : Controller
    {
        private readonly TableStorageService _tableStorageService;
        private readonly QueueService _queueService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public OrderController(TableStorageService tableStorageService, QueueService queueService, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _tableStorageService = tableStorageService;
            _queueService = queueService;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            // Only logged-in users can view orders
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserId")))
            {
                return RedirectToAction("Login", "Account");
            }

            var httpClient = _httpClientFactory.CreateClient();
            var apiBaseUrl = _configuration["FunctionApi:BaseUrl"];

            try
            {
                var httpResponseMessage = await httpClient.GetAsync($"{apiBaseUrl}order");
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    using var contentStream = await httpResponseMessage.Content.ReadAsStreamAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var orders = await JsonSerializer.DeserializeAsync<IEnumerable<Order>>(contentStream, options);

                    // If user is customer, filter orders to show only their orders
                    if (HttpContext.Session.GetString("Role") == "Customer")
                    {
                        // You'll need to link Table Storage orders with SQL users
                        // This is a placeholder - implement based on your business logic
                        orders = orders?.Where(o => /* Add customer filter logic */ true);
                    }

                    return View(orders);
                }
            }
            catch (HttpRequestException)
            {
                ViewBag.ErrorMessage = "Could not connect to the API. Please ensure the Function App is running.";
                return View(new List<Order>());
            }

            ViewBag.ErrorMessage = "Could not retrieve data from the API.";
            return View(new List<Order>());
        }

        [HttpGet]
        public async Task<IActionResult> Order()
        {
            // Only logged-in users can create orders
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserId")))
            {
                return RedirectToAction("Login", "Account");
            }

            var customers = await _tableStorageService.GetAllCustomersAsync();
            var products = await _tableStorageService.GetAllProductsAsync();

            if (customers == null || customers.Count == 0)
            {
                ModelState.AddModelError("", "No customers available. Please add a customer first");
                return View();
            }
            if (products == null || products.Count == 0)
            {
                ModelState.AddModelError("", "No products available. Please add a product first");
                return View();
            }

            ViewData["Customer"] = customers;
            ViewData["Product"] = products;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Order(Order order)
        {
            // Only logged-in users can create orders
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserId")))
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                order.Order_Date = DateTime.SpecifyKind(order.Order_Date, DateTimeKind.Utc);
                order.PartitionKey = "OrderPartition";
                order.RowKey = Guid.NewGuid().ToString();

                await _tableStorageService.AddOrderAsync(order);

                // Send message to queue
                string message = $"New order placed by customer {order.Customer_Id} of product {order.Product_Id} for R {order.TotalAmount} on {order.Order_Date}";
                await _queueService.SendMessage(message);

                TempData["Success"] = "Order placed successfully!";
                return RedirectToAction("Index");
            }

            // Reload customers and products if model state is invalid
            var customers = await _tableStorageService.GetAllCustomersAsync();
            var products = await _tableStorageService.GetAllProductsAsync();
            ViewData["Customer"] = customers;
            ViewData["Product"] = products;
            return View(order);
        }
    }
}