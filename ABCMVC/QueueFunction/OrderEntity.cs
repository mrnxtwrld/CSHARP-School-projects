using Azure;
using Azure.Data.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueueFunction
{
    class OrderEntity : ITableEntity
    {
        public string? ProductName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public string? CustomerName { get; set; }
        public string? OrderPicUrl { get; set; }
        public string? PartitionKey { get; set; } = "Order";
        public string? RowKey { get; set; } = string.Empty;
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

    }
}
