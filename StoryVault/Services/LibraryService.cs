using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StoryVault.Data;
using StoryVault.Data.Identity;
using StoryVault.Models;
using StoryVault.ViewModels;
using System.Security.Claims;

namespace StoryVault.Services
{
	public class LibraryService
	{
		private readonly StoryVaultDbContext _dbContext;
		private readonly UserManager<ApplicationUser> _userManager;

		public LibraryService(
			StoryVaultDbContext dbContext,
			UserManager<ApplicationUser> userManager)
		{
			_dbContext = dbContext;
			_userManager = userManager;
		}

		private async Task<Guid?> GetUserIdAsync(ClaimsPrincipal principal)
		{
			var user = await _userManager.GetUserAsync(principal);
			return user?.Id;
		}

		private async Task<bool> IsAdminAsync(ClaimsPrincipal principal)
		{
			var user = await _userManager.GetUserAsync(principal);
			return user != null && await _userManager.IsInRoleAsync(user, "Admin");
		}

		public async Task<List<LibraryItemViewModel>> GetLibraryAsync(ClaimsPrincipal principal)
		{
			var userId = await GetUserIdAsync(principal);
			if (userId == null)
			{
				return new List<LibraryItemViewModel>();
			}

			return await _dbContext.UserVolumes
				.Where(item => item.UserId == userId.Value)
				.Include(item => item.Volume)
				.ThenInclude(volume => volume.Series)
				.OrderBy(item => item.Volume.Series.Title)
				.ThenBy(item => item.Volume.Number)
				.Select(item => new LibraryItemViewModel
				{
					Id = item.Id,
					VolumeId = item.VolumeId,
					Status = item.Status,
					PaidPrice = item.PaidPrice,
					PurchasedAt = item.PurchasedAt,
					VolumeNumber = item.Volume.Number,
					SeriesTitle = item.Volume.Series.Title
				})
				.ToListAsync();
		}

		public async Task<bool> AddAsync(
			ClaimsPrincipal principal,
			Guid volumeId,
			UserVolumeStatus status)
		{
			if (await IsAdminAsync(principal))
			{
				return false;
			}

			var userId = await GetUserIdAsync(principal);
			if (userId == null ||
				status is not (UserVolumeStatus.Owned or UserVolumeStatus.Wishlist))
			{
				return false;
			}

			if (!await _dbContext.Volumes.AnyAsync(volume => volume.Id == volumeId))
			{
				return false;
			}

			if (await _dbContext.UserVolumes.AnyAsync(item =>
				item.UserId == userId.Value && item.VolumeId == volumeId))
			{
				return false;
			}

			_dbContext.UserVolumes.Add(new UserVolume
			{
				UserId = userId.Value,
				VolumeId = volumeId,
				Status = status
			});
			await _dbContext.SaveChangesAsync();
			return true;
		}

		public async Task<UserVolumeEditViewModel?> GetEditAsync(
			ClaimsPrincipal principal,
			Guid id)
		{
			if (await IsAdminAsync(principal))
			{
				return null;
			}

			var userId = await GetUserIdAsync(principal);
			if (userId == null)
			{
				return null;
			}

			return await _dbContext.UserVolumes
				.Include(item => item.Volume)
				.ThenInclude(volume => volume.Series)
				.Where(item => item.Id == id && item.UserId == userId.Value)
				.Select(item => new UserVolumeEditViewModel
				{
					Id = item.Id,
					VolumeId = item.VolumeId,
					Status = item.Status,
					PaidPrice = item.PaidPrice,
					PurchasedAt = item.PurchasedAt,
					VolumeNumber = item.Volume.Number,
					SeriesTitle = item.Volume.Series.Title
				})
				.SingleOrDefaultAsync();
		}

		public async Task<bool> UpdateAsync(
			ClaimsPrincipal principal,
			UserVolumeEditViewModel model)
		{
			if (await IsAdminAsync(principal))
			{
				return false;
			}

			if (model.Status is not (UserVolumeStatus.Owned or UserVolumeStatus.Wishlist))
			{
				return false;
			}

			var userId = await GetUserIdAsync(principal);
			if (userId == null)
			{
				return false;
			}

			var item = await _dbContext.UserVolumes
				.SingleOrDefaultAsync(entry =>
					entry.Id == model.Id && entry.UserId == userId.Value);
			if (item == null)
			{
				return false;
			}

			item.Status = model.Status;
			item.PaidPrice = model.PaidPrice;
			item.PurchasedAt = model.PurchasedAt;
			await _dbContext.SaveChangesAsync();
			return true;
		}

		public async Task<bool> RemoveAsync(ClaimsPrincipal principal, Guid id)
		{
			if (await IsAdminAsync(principal))
			{
				return false;
			}

			var userId = await GetUserIdAsync(principal);
			if (userId == null)
			{
				return false;
			}

			var item = await _dbContext.UserVolumes
				.SingleOrDefaultAsync(entry =>
					entry.Id == id && entry.UserId == userId.Value);
			if (item == null)
			{
				return false;
			}

			_dbContext.UserVolumes.Remove(item);
			await _dbContext.SaveChangesAsync();
			return true;
		}
	}
}
