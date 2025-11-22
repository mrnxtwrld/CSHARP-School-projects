using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace RetailMVC.Services
{
    public class BlobService
    {

        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName = "product-images"; // container name in Blob Storage

        public BlobService(string connectionString)
        {
            _blobServiceClient = new BlobServiceClient(connectionString);
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            containerClient.CreateIfNotExists();
            containerClient.SetAccessPolicy(Azure.Storage.Blobs.Models.PublicAccessType.Blob);
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);

            var blobClient = containerClient.GetBlobClient(Guid.NewGuid().ToString() + Path.GetExtension(file.FileName));

            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }

            // return the URL to be saved in Products.imageUrl
            return blobClient.Uri.ToString();
        }

        }
}
