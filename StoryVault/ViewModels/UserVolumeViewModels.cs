using System.ComponentModel.DataAnnotations;
using StoryVault.Models;

namespace StoryVault.ViewModels
{
	public class UserVolumeEditViewModel
	{
		public Guid Id { get; set; }
		public Guid VolumeId { get; set; }

		[Required]
		public UserVolumeStatus Status { get; set; }

		[Range(typeof(decimal), "0", "79228162514264337593543950335")]
		[Display(Name = "Paid price")]
		public decimal? PaidPrice { get; set; }

		[Display(Name = "Purchase date")]
		public DateOnly? PurchasedAt { get; set; }

		public int? VolumeNumber { get; set; }
		public string SeriesTitle { get; set; } = string.Empty;
	}

	public class LibraryItemViewModel
	{
		public Guid Id { get; set; }
		public Guid VolumeId { get; set; }
		public UserVolumeStatus Status { get; set; }
		public decimal? PaidPrice { get; set; }
		public DateOnly? PurchasedAt { get; set; }
		public int? VolumeNumber { get; set; }
		public string SeriesTitle { get; set; } = string.Empty;
	}
}
