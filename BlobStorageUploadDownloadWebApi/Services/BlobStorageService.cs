using BlobStorageUploadDownloadWebApi.Models;
using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Options;

namespace BlobStorageUploadDownloadWebApi.Services
{
    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobStorageService(BlobServiceClient blobServiceClient, IOptions<BlobStorageOptions> options)
        {
            var containerName = options.Value.ContainerName;
            _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
        }

        public async Task<string> UploadAsync(
            Stream content,
            string fileName,
            string contentType,
            CancellationToken cancellationToken = default)
        {
            await _containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

            var safeFileName = Path.GetFileName(fileName);
            var blobName = $"{Guid.NewGuid():N}_{safeFileName}";
            var blobClient = _containerClient.GetBlobClient(blobName);

            var uploadOptions = new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = string.IsNullOrWhiteSpace(contentType)
                        ? "application/octet-stream"
                        : contentType
                }
            };

            await blobClient.UploadAsync(content, uploadOptions, cancellationToken);
            return blobName;
        }

        public async Task<IBlobStorageService.BlobDownloadResult?> DownloadAsync(
            string fileName,
            CancellationToken cancellationToken = default)
        {
            var safeFileName = Path.GetFileName(fileName);
            var blobClient = _containerClient.GetBlobClient(safeFileName);

            if (!await blobClient.ExistsAsync(cancellationToken))
            {
                return null;
            }

            try
            {
                var response = await blobClient.DownloadContentAsync(cancellationToken: cancellationToken);
                return new IBlobStorageService.BlobDownloadResult(
                    response.Value.Content.ToStream(),
                    response.Value.Details.ContentType ?? "application/octet-stream",
                    safeFileName);
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }
    }
}
