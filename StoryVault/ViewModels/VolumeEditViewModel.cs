using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace StoryVault.ViewModels
{
	public class VolumeEditViewModel
	{
		public Guid Id { get; set; }

		[Required]
		public Guid SeriesId { get; set; }

		[Range(1, int.MaxValue)]
		public int? Number { get; set; }

		[StringLength(2048)]
		[Display(Name = "Cover URL")]
		public string? CoverUrl { get; set; }

		public IFormFile? CoverFile { get; set; }

		public string? CoverUploadError { get; set; }
		public string? OperationError { get; set; }

		[Range(typeof(decimal), "0", "79228162514264337593543950335")]
		[Display(Name = "List price")]
		public decimal ListPrice { get; set; }
	}
}
