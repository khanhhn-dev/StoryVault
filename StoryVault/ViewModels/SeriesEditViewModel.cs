using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace StoryVault.ViewModels
{
	public class SeriesEditViewModel
	{
		public Guid Id { get; set; }

		[Required]
		[StringLength(200)]
		public string Title { get; set; } = string.Empty;

		[Required]
		[StringLength(200)]
		public string Author { get; set; } = string.Empty;

		[Required]
		[StringLength(200)]
		public string Publisher { get; set; } = string.Empty;

		[Range(0, int.MaxValue)]
		public int Volumes { get; set; }

		public string? CoverUrl { get; set; }

		public IFormFile? CoverFile { get; set; }

		public string? CoverUploadError { get; set; }
		public string? OperationError { get; set; }
	}
}
