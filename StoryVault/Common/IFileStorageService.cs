namespace StoryVault.Common
{
	public interface IFileStorageService
	{
		Task<string> UploadFileAsync(
			Stream fileStream,
			string fileName,
			string containerName,
			string contentType);
		string GenerateSasUrl(string blobName, string containerName);
	}
}
