using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace LecturerClaims.Services
{
    public class FileUploadService
    {
        private readonly string _connectionString;
        private readonly string _containerName;

        public FileUploadService(string connectionString, string containerName)
        {
            _connectionString = connectionString;
            _containerName = containerName;
        }

        // This method uploads a file to Azure Blob Storage and returns the URL of the uploaded file
        public async Task<string> UploadFileAsync(IFormFile file)
        {
            var blobServiceClient = new BlobServiceClient(_connectionString);
            var blobContainerClient = blobServiceClient.GetBlobContainerClient(_containerName);

            // Create the container if it does not exist
            await blobContainerClient.CreateIfNotExistsAsync();

            // Get the BlobClient for the file
            var blobClient = blobContainerClient.GetBlobClient(file.FileName);

            // Upload the file to Azure Blob Storage
            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream);
            }

            // Return the URL of the uploaded file
            return blobClient.Uri.ToString();
        }
    }
}
