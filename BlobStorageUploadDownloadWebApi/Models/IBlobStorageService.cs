namespace BlobStorageUploadDownloadWebApi.Models
{
    public interface IBlobStorageService
    {
        public record BlobDownloadResult(Stream Content, string ContentType, string FileName);

        Task<string> UploadAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default);
        Task<BlobDownloadResult?> DownloadAsync(string fileName, CancellationToken cancellationToken = default);
    }
}
