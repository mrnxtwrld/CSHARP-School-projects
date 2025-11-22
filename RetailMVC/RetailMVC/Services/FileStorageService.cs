using System;
using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;

namespace RetailMVC.Services
{
    public class FileStorageService
    {
        private readonly ShareServiceClient _shareServiceClient;

        public FileStorageService(string connectionString)
        {
            _shareServiceClient = new ShareServiceClient(connectionString);
        }

        // Get a file share reference (like "contracts")
        private ShareClient GetShare(string shareName)
        {
            var share = _shareServiceClient.GetShareClient(shareName);
            share.CreateIfNotExists();
            return share;
        }

        // Upload a contract file
        public async Task<string> UploadContractAsync(string shareName, string directoryPath, string fileName, Stream fileStream)
        {
            var share = GetShare(shareName);
            var directory = share.GetDirectoryClient(directoryPath);
            directory.CreateIfNotExists();

            var fileClient = directory.GetFileClient(fileName); // Correct usage of GetFileClient
            await fileClient.CreateAsync(fileStream.Length);
            await fileClient.UploadRangeAsync(new HttpRange(0, fileStream.Length), fileStream);

            // Return the full path in Azure Files (you’ll save it in ContractEntity.FilePath)
            return $"{directoryPath}/{fileName}";
        }

        // Download a contract
        public async Task<Stream> DownloadContractAsync(string shareName, string filePath)
        {
            var share = GetShare(shareName);
            var directoryPath = System.IO.Path.GetDirectoryName(filePath);
            var fileName = System.IO.Path.GetFileName(filePath);

            var directory = share.GetDirectoryClient(directoryPath);
            var fileClient = directory.GetFileClient(fileName); // Correct usage of GetFileClient

            var download = await fileClient.DownloadAsync();
            return download.Value.Content;
        } 
    }
}
