using ABCMVC.Models;
using ABCMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCMVC.Controllers
{
    public class CustomerController : Controller
    {
        private readonly TableStorageService _tableStorageService;

        public CustomerController(TableStorageService tableStorageService)
        {
            _tableStorageService = tableStorageService;
        }

        public async Task<IActionResult> Index()
        {
            // Only admins can view customer list
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index", "Home");
            }

            var customers = await _tableStorageService.GetAllCustomersAsync();
            return View(customers);
        }

        [HttpGet]
        public IActionResult AddCustomer()
        {
            // Only admins can add customers
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddCustomer(Customer customer)
        {
            // Only admins can add customers
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index");
            }

            customer.PartitionKey = "CustomerPartition";
            customer.RowKey = Guid.NewGuid().ToString();
            await _tableStorageService.AddCustomerAsync(customer);
            TempData["Success"] = "Customer added successfully!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string partitionKey, string rowKey)
        {
            // Only admins can delete customers
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index");
            }

            await _tableStorageService.DeleteCustomerAsync(partitionKey, rowKey);
            TempData["Success"] = "Customer deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}