using Azure.Storage.Blobs;

namespace EventEaseApp.Data
{
    public class BlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private const string ContainerName = "venue-images";

        public BlobStorageService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("AzureBlobStorage")
                ?? "UseDevelopmentStorage=true";

            _blobServiceClient = new BlobServiceClient(connectionString);
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
                await containerClient.CreateIfNotExistsAsync();

                // Create unique filename
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + fileName;

                var blobClient = containerClient.GetBlobClient(uniqueFileName);

                await blobClient.UploadAsync(fileStream, overwrite: true);

                return blobClient.Uri.ToString(); // Returns the full URL
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to upload image: {ex.Message}");
            }
        }
    }
}