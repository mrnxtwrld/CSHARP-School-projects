using Azure.Data.Tables;
using ABCMVC.Models;
using Azure;
using ABCMVC.Models.TableStorage;

namespace ABCMVC.Services 
{
    public class TableStorageService
    {
        // Implementation for Table Storage Service 
        public readonly TableClient _customerTableClient;
        public readonly TableClient _productTableClient;
        public readonly TableClient _orderTableClient;
        public TableStorageService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Azure Storage connection string not provided.", nameof(connectionString));
            _customerTableClient = new TableClient(connectionString, "Customer");
            _productTableClient = new TableClient(connectionString, "Product");
            _orderTableClient = new TableClient(connectionString, "Orders" );

            // Ensure tables exist (safe even if they already do)
            _customerTableClient.CreateIfNotExists();
            _productTableClient.CreateIfNotExists();
            _orderTableClient.CreateIfNotExists();
        }

        public async Task<Product> GetProductAsync(string productId)
        {
            try
            {
                // Query for the product by RowKey (assuming RowKey is the product ID)
                var product = await _productTableClient.GetEntityAsync<Product>("ProductPartition", productId);
                return product.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                // Product not found
                return null;
            }
            catch (Exception ex)
            {
                // Log the error or handle accordingly
                Console.WriteLine($"Error retrieving product {productId}: {ex.Message}");
                return null;
            }
        }
        public async Task<Product> GetProductAsync(string partitionKey, string rowKey)
        {
            try
            {
                var product = await _productTableClient.GetEntityAsync<Product>(partitionKey, rowKey);
                return product.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }
        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            var customers = new List<Customer>();
            await foreach (var customer in _customerTableClient.QueryAsync<Customer>())
            {
                customers.Add(customer);
            }
            return customers;
        }

         public async Task AddCustomerAsync(Customer customer)
        {
            if (string.IsNullOrEmpty(customer.PartitionKey) || string.IsNullOrEmpty(customer.RowKey))
            {
                throw new ArgumentException("PartitionKey and RowKey must be set.");
            }
            // Ensure all DateTime properties are UTC
            if (customer.CreatedUtc.Kind == DateTimeKind.Unspecified)
            {
                customer.CreatedUtc = DateTime.SpecifyKind(customer.CreatedUtc, DateTimeKind.Utc);
            }

            try
            {
                await _customerTableClient.AddEntityAsync(customer);
            }
            catch (RequestFailedException ex)
            {
                throw new Exception("Error adding entity to table storage", ex);
            }
        }

        public async Task DeleteCustomerAsync(string partitionKey, string rowKey)
        {
            await _customerTableClient.DeleteEntityAsync(partitionKey, rowKey);
        }
        public async Task<List<Product>> GetAllProductsAsync()
        {
            var products = new List<Product>();
            await foreach (var product in _productTableClient.QueryAsync<Product>())
            {
                products.Add(product);
            }
            return products;
        }
        public async Task AddProductAsync(Product product)
        {
            if (string.IsNullOrEmpty(product.PartitionKey) || string.IsNullOrEmpty(product.RowKey))
            {
                throw new ArgumentException("PartitionKey and RowKey must be set.");
            }
            try
            {
                await _productTableClient.AddEntityAsync(product);
            }
            catch (RequestFailedException ex)
            {
                throw new Exception("Error adding entity to table storage", ex);
            }
        }
        public async Task DeleteProductAsync(string partitionKey, string rowKey)
        {
            await _productTableClient.DeleteEntityAsync(partitionKey, rowKey);
        }
        public async Task AddOrderAsync(Order order)
        {
            if (string.IsNullOrEmpty(order.PartitionKey) || string.IsNullOrEmpty(order.RowKey))
            {
                throw new ArgumentException("PartitionKey and RowKey must be set.");
            }
            try
            {
                await _orderTableClient.AddEntityAsync(order);
            }
            catch (RequestFailedException ex)
            {
                throw new InvalidOperationException("Error adding order to" + "table storage" ,ex);
            }
        }
        public async Task<List<Order>> GetAllOrderAsync()
        {
            var orders = new List<Order>();
            await foreach (var order in _orderTableClient.QueryAsync<Order>())
            {
                orders.Add(order);
            }
            return orders;
        }

        internal async Task DeleteOrderAsync(string partitionKey, string rowKey)
        {
            throw new NotImplementedException();
        }
    }
}
