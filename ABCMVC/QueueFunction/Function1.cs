using System;
using System.Net;
using System.Text.Json;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Files.Shares;
using Azure.Storage.Queues.Models;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace QueueFunction;

public class Function1
{
    private readonly ILogger<Function1> _logger;
    private readonly string _storageConnectionString;
    private TableClient _tableClient;
    private BlobContainerClient _blobContainerClient;
    

    public Function1(ILogger<Function1> logger)
    {
        _logger = logger;
        _storageConnectionString = "DefaultEndpointsProtocol=https;AccountName=st10459383;AccountKey=oYLGkW+HKCDX+J8nOEFwVQavyQMUtuZ1+fgw8B96EsVeXTzmzkn/8+Own4Gw0FNgi/fA++aosSP8+AStgDOISQ==;EndpointSuffix=core.windows.net";
        var serviceClient = new TableServiceClient(_storageConnectionString);
        _tableClient = serviceClient.GetTableClient("OrderTable");
        _blobContainerClient = new BlobContainerClient(_storageConnectionString, "order-pics");
        //create the blob container if it doesn't exist
        _blobContainerClient.CreateIfNotExists(Azure.Storage.Blobs.Models.PublicAccessType.Blob);
        

    }

    /*[Function(nameof(Function1))]
    public void Run([QueueTrigger("orders", Connection = "connection")] QueueMessage message)
    {
        _logger.LogInformation("C# Queue trigger function processed: {messageText}", message.MessageText);
    }*/ 
    
    [Function(nameof(QueueOrderSender))]
    public async Task QueueOrderSender([QueueTrigger("orders", Connection = "connection")] QueueMessage message)
    {
        _logger.LogInformation($"C# Queue trigger function processed: {message.MessageText}");
        //create table if not exists
        await _tableClient.CreateIfNotExistsAsync();

        //1 manually deserialize the JSON string into our object
        var order = JsonSerializer.Deserialize<OrderEntity>(message.MessageText);

        if (order == null)
        {
            _logger.LogError("Failed to deserialize JSON message.");
            return;
        }
        //critical step : set the PartitionKey and RowKey
       order.RowKey = Guid.NewGuid().ToString();
        order.PartitionKey = "Order";

        _logger.LogInformation($"Saving entity with RowKey: {order.RowKey}");

        //3. manually insert the entity into the table
        await _tableClient.AddEntityAsync(order);
        _logger.LogInformation("Entity with RowKey saved successfully.");


    }

    [Function("GetOrder")]
    public async Task<HttpResponseData> GetOrder(
           [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "order")] HttpRequestData req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request to get people.");

        try
        {
            //query all entities in the table
            var order = await _tableClient.QueryAsync<OrderEntity>().ToListAsync();
            //serialize to JSON
            //create an OK (200) RESPONSE ANnd write the list of people as JSON.
            var response = req.CreateResponse(HttpStatusCode.OK);

            await response.WriteAsJsonAsync(order);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order.");
            var response = req.CreateResponse(HttpStatusCode.InternalServerError);
            await response.WriteStringAsync("Error retrieving order.");
            return response;
        }
    }
    [Function("AddOrderWithImage")]
    public async Task<HttpResponseData> AddPersonwithImage(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "order-pics")] HttpRequestData req)
    {
        _logger.LogInformation("C# HTTP trigger function" +
            "to add order with image received a request.");
        var newOrder = new OrderEntity();
        string? uploadedBlobUrl = null;
        //1 parse the multipart form data
        var multipartReader = new MultipartReader(req.Headers.GetValues("Content-Type").First().Split(';')[1].Trim().Split('=')[1], req.Body);
        var section = await multipartReader.ReadNextSectionAsync();

        while (section != null)
        {
            var contentDisposition = section.Headers["Content-Disposition"].ToString();
            var name = contentDisposition.Split(';')[1].Trim().Split('=')[1].Trim('"');

            if (name == "ProductName " || name == "Price" || name == "Quantity" || name == "CustomerName")
            {
                var value = await new StreamReader(section.Body).ReadToEndAsync();
                if (name == "ProductName") newOrder.ProductName = value;
                if (name == "Price") newOrder.Price = int.Parse(value);
                if (name == "Quantity") newOrder.Quantity = int.Parse(value);
                if (name == "CustomerName") newOrder.CustomerName = value;
            }
            else if (name == "OrderImage")
            {
                //2 process the file upload
                var fileName = contentDisposition.Split(';')[2].Trim().Split('=')[1].Trim('"');
                var uniqueFileName = $"{Guid.NewGuid()}-{Path.GetFileName(fileName)}{Path.GetExtension(fileName)}";
                var blobClient = _blobContainerClient.GetBlobClient(uniqueFileName);
                await blobClient.UploadAsync(section.Body, true);
                uploadedBlobUrl = blobClient.Uri.ToString();
            }
            section = await multipartReader.ReadNextSectionAsync();
        }
        //3 validate and save to table storage
        if (string.IsNullOrEmpty(newOrder.ProductName) ||
            newOrder.Price >=0 ||  
            newOrder.Quantity >=0 ||
            string.IsNullOrEmpty(newOrder.CustomerName) ||
            string.IsNullOrEmpty(uploadedBlobUrl))
        {
            return req.CreateResponse(HttpStatusCode.NotFound);
        }
        newOrder.PartitionKey = "People";
        newOrder.RowKey = Guid.NewGuid().ToString();
        newOrder.OrderPicUrl = uploadedBlobUrl;

        await _tableClient.AddEntityAsync(newOrder);
        _logger.LogInformation($"Successfully added {newOrder.ProductName}" +
            $" and uploaded their picture.");

        return req.CreateResponse(HttpStatusCode.Created);
    }
   

       
    }


    