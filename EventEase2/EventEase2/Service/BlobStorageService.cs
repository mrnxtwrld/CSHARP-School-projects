// Service/BlobStorageService.cs
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System;
using System.Threading.Tasks;

namespace EventEase2.Service
{
    public class BlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;
        private BlobContainerClient? _containerClient;

        public BlobStorageService(string connectionString, string containerName)
        {
            _blobServiceClient = new BlobServiceClient(connectionString);
            _containerName = containerName;
        }

        public async Task<BlobContainerClient> GetContainerAsync()
        {
            if (_containerClient != null)
                return _containerClient;

            _containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            await _containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);
            return _containerClient;
        }

        public async Task<BlobClient> GetBlobClientAsync(string fileName)
        {
            var container = await GetContainerAsync();
            return container.GetBlobClient(fileName);
        }

        public async Task<List<string>> ListFilesAsync()
        {
            var container = await GetContainerAsync();
            var urls = new List<string>();
            await foreach (var blobItem in container.GetBlobsAsync())
            {
                var uri = container.GetBlobClient(blobItem.Name).Uri.ToString();
                urls.Add(uri);
            }
            return urls;
        }
    }
}

