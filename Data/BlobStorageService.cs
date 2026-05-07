using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace EventEaseApp.Data
{
    public class BlobStorageService
    {
        private readonly string _connectionString;
        private readonly string _containerName = "venue-images";

        public BlobStorageService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AzureStorage") ?? "UseDevelopmentStorage=true";
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName)
        {
            try
            {
                var blobServiceClient = new BlobServiceClient(_connectionString);
                var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);
                await containerClient.CreateIfNotExistsAsync(Azure.Storage.Blobs.Models.PublicAccessType.Blob);

                var blobClient = containerClient.GetBlobClient(fileName);
                await blobClient.UploadAsync(fileStream, true);

                return blobClient.Uri.ToString();
            }
            catch (Exception ex)
            {
                // This prevents the crash if Azurite is not running
                throw new Exception("UPLOAD ERROR: Ensure the Azurite Emulator is running to use Azure Storage Explorer. " + ex.Message);
            }
        }
    }
}
