namespace StoryVault.ViewModels
{
	public class AdminOverviewViewModel
	{
		public int UserCount { get; set; }
		public int SeriesCount { get; set; }
		public int VolumeCount { get; set; }

		public IReadOnlyCollection<AdminUserViewModel> Users { get; set; } =
			Array.Empty<AdminUserViewModel>();
		public IReadOnlyCollection<AdminSeriesViewModel> Series { get; set; } =
			Array.Empty<AdminSeriesViewModel>();
		public IReadOnlyCollection<AdminVolumeViewModel> Volumes { get; set; } =
			Array.Empty<AdminVolumeViewModel>();
	}

	public class AdminUserViewModel
	{
		public Guid Id { get; set; }
		public string Email { get; set; } = string.Empty;
		public string FullName { get; set; } = string.Empty;
	}

	public class AdminSeriesViewModel
	{
		public Guid Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Author { get; set; } = string.Empty;
		public string Publisher { get; set; } = string.Empty;
	}

	public class AdminVolumeViewModel
	{
		public Guid Id { get; set; }
		public string SeriesTitle { get; set; } = string.Empty;
		public int? Number { get; set; }
		public decimal ListPrice { get; set; }
	}
}
