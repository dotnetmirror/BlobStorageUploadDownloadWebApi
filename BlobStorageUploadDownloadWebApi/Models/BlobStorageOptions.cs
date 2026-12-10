namespace BlobStorageUploadDownloadWebApi.Models
{
    public class BlobStorageOptions
    {
        public const string AzureBlobStorage = "AzureBlobStorage";
    public string ConnectionString { get; set; } = string.Empty;
        public string ContainerName { get; set; } = string.Empty;
    }
}

