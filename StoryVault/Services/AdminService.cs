using Microsoft.EntityFrameworkCore;
using StoryVault.Data;
using StoryVault.Data.Identity;
using StoryVault.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace StoryVault.Services
{
	public class AdminService
	{
		private readonly StoryVaultDbContext _dbContext;
		private readonly UserManager<ApplicationUser> _userManager;

		public AdminService(
			StoryVaultDbContext dbContext,
			UserManager<ApplicationUser> userManager)
		{
			_dbContext = dbContext;
			_userManager = userManager;
		}

		public async Task<AdminOverviewViewModel> GetOverviewAsync()
		{
			var users = await _userManager.Users
				.OrderBy(user => user.Email)
				.Select(user => new AdminUserViewModel
				{
					Id = user.Id,
					Email = user.Email ?? string.Empty,
					FullName = user.FullName ?? string.Empty
				})
				.ToListAsync();

			var series = await _dbContext.Series
				.OrderBy(item => item.Title)
				.Select(item => new AdminSeriesViewModel
				{
					Id = item.Id,
					Title = item.Title,
					Author = item.Author,
					Publisher = item.Publisher
				})
				.ToListAsync();

			var volumes = await _dbContext.Volumes
				.Include(volume => volume.Series)
				.OrderBy(volume => volume.Series.Title)
				.ThenBy(volume => volume.Number)
				.Select(volume => new AdminVolumeViewModel
				{
					Id = volume.Id,
					SeriesTitle = volume.Series.Title,
					Number = volume.Number,
					ListPrice = volume.ListPrice
				})
				.ToListAsync();

			return new AdminOverviewViewModel
			{
				UserCount = users.Count,
				SeriesCount = series.Count,
				VolumeCount = volumes.Count,
				Users = users,
				Series = series,
				Volumes = volumes
			};
		}
	}
}
