using Microsoft.AspNetCore.Mvc;
using RetailMVC.Models;
using RetailMVC.Services;

namespace RetailMVC.Controllers
{
    public class CustomerController : Controller
    {
        private readonly TableService _tableService;

        public CustomerController(TableService tableService)
        {
            _tableService = tableService;
        }

        private const string TableName = "Customers";

        // GET: Customers
        public IActionResult Index()
        {
            var customers = _tableService.QueryEntities<Customer>(TableName, "PartitionKey eq 'CUST'");
            return View(customers);
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(string partitionKey, string rowKey)
        {
            if (string.IsNullOrEmpty(partitionKey) || string.IsNullOrEmpty(rowKey))
                return BadRequest();//nothing to query

            var customer = await _tableService.GetEntityAsync<Customer>(TableName, partitionKey, rowKey);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                customer.PartitionKey = "CUST";
                customer.RowKey = Guid.NewGuid().ToString();
                customer.CreatedUtc = DateTime.UtcNow;

                await _tableService.UpsertEntityAsync(TableName, customer);
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(string partitionKey, string rowKey)
        {
            if (string.IsNullOrEmpty(partitionKey) || string.IsNullOrEmpty(rowKey))
                return BadRequest();

            var customer = await _tableService.GetEntityAsync<Customer>(TableName, partitionKey, rowKey);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: Customers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string partitionKey,string rowKey, Customer customer)
        {
            if (string.IsNullOrEmpty(customer.PartitionKey) || string.IsNullOrEmpty(customer.RowKey))
                return BadRequest();

            if (ModelState.IsValid)
            {
                //ensure createdUtc is always stored in UTC
                customer.CreatedUtc = DateTime.SpecifyKind(customer.CreatedUtc, DateTimeKind.Utc);
await _tableService.UpsertEntityAsync(TableName, customer);
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(string partitionKey, string rowKey)
        {
            if (string.IsNullOrEmpty(partitionKey) || string.IsNullOrEmpty(rowKey))
                return BadRequest();

            var customer = await _tableService.GetEntityAsync<Customer>(TableName, partitionKey, rowKey);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string partitionKey, string rowKey)
        {
            if (string.IsNullOrEmpty(partitionKey) || string.IsNullOrEmpty(rowKey))
                return BadRequest();

            await _tableService.DeleteEntityAsync(TableName, partitionKey, rowKey);
            return RedirectToAction(nameof(Index));
        }
    }
}
