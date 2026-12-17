using Medo;

namespace StoryVault.Models
{
	public class Series
	{
		public Series()
		{
			Id = Uuid7.NewUuid7().ToGuid();
		}

		public Guid Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Author { get; set; } = string.Empty;
		public string Publisher { get; set; } = string.Empty;
		public Guid CreatedByUserId { get; set; }
		public int Volumes { get; set; }
		public string? CoverUrl { get; set; }
		public bool IsOneShot { get; set; }

		public ICollection<Volume> VolumeItems { get; set; } = new List<Volume>();
	}
}
