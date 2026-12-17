using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;

namespace StoryVault.Common
{
	public class AzureBlobStorageService : IFileStorageService
	{
		private readonly BlobServiceClient _blobServiceClient;

		public AzureBlobStorageService(IConfiguration configuration)
		{
			var connectionString = configuration["AzureBlob:ConnectionStrings"];
			if (string.IsNullOrWhiteSpace(connectionString))
			{
				throw new InvalidOperationException("Thiếu cấu hình AzureBlob:ConnectionStrings.");
			}

			_blobServiceClient = new BlobServiceClient(connectionString);
		}

		public async Task<string> UploadFileAsync(
			Stream fileStream,
			string fileName,
			string containerName,
			string contentType)
		{
			var container = _blobServiceClient.GetBlobContainerClient(containerName);
			await container.CreateIfNotExistsAsync(PublicAccessType.None);

			var blob = container.GetBlobClient(fileName);
			await blob.UploadAsync(fileStream, new BlobUploadOptions
			{
				HttpHeaders = new BlobHttpHeaders
				{
					ContentType = contentType
				}
			});
			return blob.Uri.ToString();
		}

		public string GenerateSasUrl(string blobName, string containerName)
		{
			if (Uri.TryCreate(blobName, UriKind.Absolute, out var absoluteUri))
			{
				var path = Uri.UnescapeDataString(absoluteUri.AbsolutePath);
				var marker = "/" + containerName + "/";
				var markerIndex = path.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
				if (markerIndex >= 0)
				{
					blobName = path[(markerIndex + marker.Length)..];
				}
				else
				{
					blobName = path.Trim('/');
				}
			}

			var container = _blobServiceClient.GetBlobContainerClient(containerName);
			var blob = container.GetBlobClient(blobName);
			if (!blob.CanGenerateSasUri)
			{
				throw new InvalidOperationException("Không thể tạo SAS URL cho blob.");
			}

			return blob.GenerateSasUri(
				BlobSasPermissions.Read,
				DateTimeOffset.UtcNow.AddHours(1)).ToString();
		}
	}
}
