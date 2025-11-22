using Azure.Data.Tables;

namespace RetailMVC.Services
{
    public class TableService
    {
        private readonly TableServiceClient _tableServiceClient;

        public TableService(string connectionString)
        {
            _tableServiceClient = new TableServiceClient(connectionString);
        }

        // Ensure table exists
        private TableClient GetTable(string tableName)
        {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            tableClient.CreateIfNotExists();
            return tableClient;
        }

        // Insert or update (upsert) entity
        public async Task UpsertEntityAsync<T>(string tableName, T entity) where T : class, ITableEntity, new()
        {
            var table = GetTable(tableName);
            await table.UpsertEntityAsync(entity);
        }

        // Get single entity by PK + RK
        public async Task<T?> GetEntityAsync<T>(string tableName, string partitionKey, string rowKey) where T : class, ITableEntity, new()
        {
            var table = GetTable(tableName);
            try
            {
                var response = await table.GetEntityAsync<T>(partitionKey, rowKey);
                return response.Value;
            }
            catch (Azure.RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        // Query entities with OData filter
        public IEnumerable<T> QueryEntities<T>(string tableName, string filter = null) where T : class, ITableEntity, new()
        {
            var table = GetTable(tableName);
            return table.Query<T>(filter);
        }

        // Delete entity
        public async Task DeleteEntityAsync(string tableName, string partitionKey, string rowKey)
        {
            var table = GetTable(tableName);
            await table.DeleteEntityAsync(partitionKey, rowKey);
        }
    }
}
