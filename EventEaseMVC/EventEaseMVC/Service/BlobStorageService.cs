// BlobService.cs
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;

public class BlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly BlobContainerClient _containerClient;

    public BlobStorageService(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AzureBlobStorage");
        _blobServiceClient = new BlobServiceClient(connectionString);
        
        var containerName = configuration["AzureBlob:ContainerName"];
        if (string.IsNullOrEmpty(containerName))
        {
            throw new ArgumentNullException(nameof(containerName), "Container name is not configured properly in appsettings.json.");

        }
        _containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
    }



    public async Task<string> UploadFileAsync(IFormFile file)
    {
        if (file == null || file.Length == 0) return null;

        var blobClient = _containerClient.GetBlobClient(Guid.NewGuid().ToString() + Path.GetExtension(file.FileName));

        using (var stream = file.OpenReadStream())
        {
            await blobClient.UploadAsync(stream, new BlobHttpHeaders { ContentType = file.ContentType });
        }

        return blobClient.Uri.ToString();
    }

    public async Task DeleteFileAsync(string blobUrl)
    {
        if (string.IsNullOrEmpty(blobUrl)) return;

        var blobUri = new Uri(blobUrl);
        var blobName = Path.GetFileName(blobUri.LocalPath);

        var blobClient = _containerClient.GetBlobClient(blobName);
        await blobClient.DeleteIfExistsAsync();
    }
}