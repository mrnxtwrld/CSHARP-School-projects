using Azure.Storage.Queues;
using System.Text.Json;

namespace TestQueue
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
           var connectionString = "DefaultEndpointsProtocol=https;AccountName=st10459383;AccountKey=oYLGkW+HKCDX+J8nOEFwVQavyQMUtuZ1+fgw8B96EsVeXTzmzkn/8+Own4Gw0FNgi/fA++aosSP8+AStgDOISQ==;EndpointSuffix=core.windows.net";

               
                 var queueClient = new QueueClient(connectionString, "order",
                new QueueClientOptions { MessageEncoding = QueueMessageEncoding.Base64 } //ensure its base64
                );
            //create the queue if it doesn't exist
            await queueClient.CreateIfNotExistsAsync();
            //build test object
            var order = new { ProductName = "Waffles", Price="24", Quantity="1", CustomerName="nganeneo" };
            //serialize to JSON
            string json = JsonSerializer.Serialize(order);
            //send as plain json string
            await queueClient.SendMessageAsync(json);
            Console.WriteLine($"Message sent: {json}");
        }
    }
}
