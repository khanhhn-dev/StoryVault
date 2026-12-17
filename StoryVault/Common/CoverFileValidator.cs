using Microsoft.AspNetCore.Http;

namespace StoryVault.Common
{
	public static class CoverFileValidator
	{
		public const long MaxFileSizeBytes = 5 * 1024 * 1024;

		public static async Task<(bool IsValid, string? ContentType, string? Error)> ValidateAsync(
			IFormFile? file)
		{
			if (file == null || file.Length == 0)
			{
				return (true, null, null);
			}

			if (file.Length > MaxFileSizeBytes)
			{
				return (false, null, "Ảnh bìa không được vượt quá 5 MB.");
			}

			await using var stream = file.OpenReadStream();
			var header = new byte[12];
			var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length));

			if (bytesRead >= 3 &&
				header[0] == 0xFF &&
				header[1] == 0xD8 &&
				header[2] == 0xFF)
			{
				return (true, "image/jpeg", null);
			}

			if (bytesRead >= 8 &&
				header[0] == 0x89 &&
				header[1] == 0x50 &&
				header[2] == 0x4E &&
				header[3] == 0x47 &&
				header[4] == 0x0D &&
				header[5] == 0x0A &&
				header[6] == 0x1A &&
				header[7] == 0x0A)
			{
				return (true, "image/png", null);
			}

			if (bytesRead >= 12 &&
				header[0] == 0x52 &&
				header[1] == 0x49 &&
				header[2] == 0x46 &&
				header[3] == 0x46 &&
				header[8] == 0x57 &&
				header[9] == 0x45 &&
				header[10] == 0x42 &&
				header[11] == 0x50)
			{
				return (true, "image/webp", null);
			}

			return (false, null, "Ảnh bìa phải có định dạng JPG, PNG hoặc WebP.");
		}
	}
}
