using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace IncidentApi.Services
{
    public class BlobService : IBlobService
    {
        private readonly BlobContainerClient _containerClient;
        public BlobService(IConfiguration config)
        {
            var conn = config["Azure:BlobStorageConnectionString"];
            var container = config["Azure:BlobContainerName"] ?? "incident-attachments";
            var client = new BlobServiceClient(conn);
            _containerClient = client.GetBlobContainerClient(container);
            _containerClient.CreateIfNotExists(PublicAccessType.Blob);
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType)
        {
            var blobClient = _containerClient.GetBlobClient($"{Guid.NewGuid()}_{Path.GetFileName(fileName)}");
            var headers = new BlobHttpHeaders { ContentType = contentType };
            await blobClient.UploadAsync(fileStream, headers);
            return blobClient.Uri.ToString();
        }
    }
}
