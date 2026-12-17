using Medo;

namespace StoryVault.Models
{
	public class Volume
	{
		public Volume()
		{
			Id = Uuid7.NewUuid7().ToGuid();
		}

		public Guid Id { get; set; }
		public Guid SeriesId { get; set; }
		public int? Number { get; set; }
		public string? CoverUrl { get; set; }
		public decimal ListPrice { get; set; }
		public Guid CreatedByUserId { get; set; }

		public Series Series { get; set; } = null!;
		public ICollection<UserVolume> UserVolumes { get; set; } = new List<UserVolume>();
	}
}
