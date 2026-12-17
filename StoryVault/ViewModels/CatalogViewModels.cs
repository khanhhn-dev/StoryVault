namespace StoryVault.ViewModels
{
	public class SeriesListViewModel
	{
		public Guid Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Author { get; set; } = string.Empty;
		public string Publisher { get; set; } = string.Empty;
		public int Volumes { get; set; }
		public bool CanEdit { get; set; }
		public string? CoverUrl { get; set; }
		public bool IsOneShot { get; set; }
	}

	public class VolumeListViewModel
	{
		public Guid Id { get; set; }
		public Guid SeriesId { get; set; }
		public string SeriesTitle { get; set; } = string.Empty;
		public int? Number { get; set; }
		public string? CoverUrl { get; set; }
		public decimal ListPrice { get; set; }
		public bool CanEdit { get; set; }
	}
}
