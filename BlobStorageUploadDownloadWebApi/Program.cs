using Azure.Storage.Blobs;
using BlobStorageUploadDownloadWebApi.Models;
using BlobStorageUploadDownloadWebApi.Services;
var builder = WebApplication.CreateBuilder(args);
        
// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<BlobStorageOptions>(builder.Configuration.GetSection(BlobStorageOptions.AzureBlobStorage));

builder.Services.AddSingleton(sp =>
{
    var connectionString = builder.Configuration[$"{BlobStorageOptions.AzureBlobStorage}:ConnectionString"];
    return new BlobServiceClient(connectionString);
});

builder.Services.AddScoped<IBlobStorageService, BlobStorageService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
        app.UseSwagger();
        app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();



public class BlobStorageOptions
{
    public const string AzureBlobStorage = "AzureBlobStorage";

    public string ConnectionString { get; set; } = string.Empty;
    public string ContainerName { get; set; } = string.Empty;
}
