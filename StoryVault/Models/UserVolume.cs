using Medo;
namespace StoryVault.Models
{
	public class UserVolume
	{
		public UserVolume()
		{
			Id = Uuid7.NewUuid7().ToGuid();
		}

		public Guid Id { get; set; }
		public Guid UserId { get; set; }
		public Guid VolumeId { get; set; }
		public UserVolumeStatus Status { get; set; }
		public decimal? PaidPrice { get; set; }
		public DateOnly? PurchasedAt { get; set; }

		public Volume Volume { get; set; } = null!;
	}

	public enum UserVolumeStatus
	{
		Owned,
		Wishlist
	}
}
