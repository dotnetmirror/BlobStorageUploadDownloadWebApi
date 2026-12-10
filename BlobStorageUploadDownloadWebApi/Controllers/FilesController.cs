using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BlobStorageUploadDownloadWebApi.Models;

namespace BlobStorageUploadDownloadWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private const long MaxFileSizeBytes = 50 * 1024 * 1024; // 50 MB example limit        private readonly IBlobStorageService _blobStorageService;
        private readonly IBlobStorageService _blobStorageService;

        public FilesController(IBlobStorageService blobStorageService)
        {
            _blobStorageService = blobStorageService;
        }

        [HttpPost("upload")]
        [RequestSizeLimit(MaxFileSizeBytes)]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload(IFormFile? file, CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0)
            {
                return BadRequest("Please select a non-empty file to upload.");
            }

            if (file.Length > MaxFileSizeBytes)
            {
                return BadRequest($"File size exceeds the {MaxFileSizeBytes / (1024 * 1024)} MB limit.");
            }

            await using var stream = file.OpenReadStream();
            var blobName = await _blobStorageService.UploadAsync(
                stream,
                file.FileName,
                file.ContentType,
                cancellationToken);

            return Ok(new
            {
                blobName,
                downloadUrl = Url.Action(nameof(Download), new { fileName = blobName })
            });
        }

        [HttpGet("download/{fileName}")]
        public async Task<IActionResult> Download([FromRoute] string fileName, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return BadRequest("File name is required.");
            }

            var result = await _blobStorageService.DownloadAsync(fileName, cancellationToken);
            if (result is null)
            {
                return NotFound($"File '{fileName}' was not found.");
            }

            // ASP.NET Core disposes the returned stream after the response completes
            return File(result.Content, result.ContentType, fileDownloadName: result.FileName);
        }


    }
}
