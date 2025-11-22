using Microsoft.AspNetCore.Mvc;
using RetailMVC.Models;
using RetailMVC.Services;

namespace RetailMVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly TableService _tableService;
        private const string TableName = "Products";

        public ProductsController(TableService tableService)
        {
            _tableService = tableService;
        }

        // GET: Products
        public IActionResult Index()
        {
            var products = _tableService.QueryEntities<Products>(TableName);
            return View(products);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(string partitionKey, string rowKey)
        {
            if (string.IsNullOrEmpty(partitionKey) || string.IsNullOrEmpty(rowKey))
                return BadRequest();

            var product = await _tableService.GetEntityAsync<Products>(TableName, partitionKey, rowKey);
            if (product == null) return NotFound();
            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Products product, IFormFile imageFile, [FromServices] BlobService blobService)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Upload the image to Blob Storage
                    product.imageUrl = await blobService.UploadFileAsync(imageFile);
                }
                product.PartitionKey = "CATEGORY:" + product.Category;
                product.RowKey = Guid.NewGuid().ToString();
                product.UpdatedUtc = DateTime.UtcNow;

                await _tableService.UpsertEntityAsync("Products", product);
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(string partitionKey, string rowKey)
        {
            if (string.IsNullOrEmpty(partitionKey) || string.IsNullOrEmpty(rowKey))
                return BadRequest();

            var product = await _tableService.GetEntityAsync<Products>(TableName, partitionKey, rowKey);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string partitionKey, string rowKey, Products product)
        {
            if (partitionKey != product.PartitionKey || rowKey != product.RowKey)
                return BadRequest();

            if (ModelState.IsValid)
            {
                product.UpdatedUtc = DateTime.UtcNow;

                await _tableService.UpsertEntityAsync(TableName, product);
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(string partitionKey, string rowKey)
        {
            var product = await _tableService.GetEntityAsync<Products>(TableName, partitionKey, rowKey);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string partitionKey, string rowKey)
        {
            await _tableService.DeleteEntityAsync(TableName, partitionKey, rowKey);
            return RedirectToAction(nameof(Index));
        }
    }
    }
