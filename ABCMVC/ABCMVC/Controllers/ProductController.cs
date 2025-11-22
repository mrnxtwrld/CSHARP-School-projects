using ABCMVC.Models.TableStorage;
using ABCMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCMVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly BlobService _blobService;
        private readonly TableStorageService _tableStorageService;

        public ProductController(BlobService blobService, TableStorageService tableStorageService)
        {
            _blobService = blobService;
            _tableStorageService = tableStorageService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _tableStorageService.GetAllProductsAsync();
            return View(products);
        }

        // Add to Cart functionality
        [HttpPost]
        public IActionResult AddToCart(string productId, int quantity = 1)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserId")))
            {
                return RedirectToAction("Login", "Account");
            }

            return RedirectToAction("Add", "Cart", new { productId, quantity });
        }

        [HttpGet]
        public IActionResult AddProduct()
        {
            // Only admins can add products
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product, IFormFile file)
        {
            // Only admins can add products
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index");
            }

            if (file != null)
            {
                using var stream = file.OpenReadStream();
                var imageUrl = await _blobService.UploadsAsync(stream, file.FileName);
                product.ImageUrl = imageUrl;
            }

            if (ModelState.IsValid)
            {
                product.PartitionKey = "ProductPartition";
                product.RowKey = Guid.NewGuid().ToString();
                await _tableStorageService.AddProductAsync(product);
                TempData["Success"] = "Product added successfully!";
                return RedirectToAction("Index");
            }
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string partitionKey, string rowKey, string imageUrl)
        {
            // Only admins can delete products
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index");
            }

            if (!string.IsNullOrEmpty(imageUrl))
            {
                await _blobService.DeleteBlobAsync(imageUrl);
            }

            await _tableStorageService.DeleteProductAsync(partitionKey, rowKey);
            TempData["Success"] = "Product deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}