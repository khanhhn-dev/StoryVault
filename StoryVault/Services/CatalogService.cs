using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using StoryVault.Data;
using StoryVault.Data.Identity;
using StoryVault.Models;
using StoryVault.ViewModels;
using System.Security.Claims;
using Medo;
using StoryVault.Common;

namespace StoryVault.Services
{
	public class CatalogService
	{
		private readonly StoryVaultDbContext _dbContext;
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly IFileStorageService _fileStorageService;
		public string? OperationError { get; private set; }

		public CatalogService(
			StoryVaultDbContext dbContext,
			UserManager<ApplicationUser> userManager,
			IFileStorageService fileStorageService)
		{
			_dbContext = dbContext;
			_userManager = userManager;
			_fileStorageService = fileStorageService;
		}

		public async Task<Guid?> GetUserIdAsync(ClaimsPrincipal principal)
		{
			var user = await _userManager.GetUserAsync(principal);
			return user?.Id;
		}

		public async Task<List<SeriesListViewModel>> GetSeriesListAsync(ClaimsPrincipal principal)
		{
			return await GetSeriesListAsync(principal, null);
		}

		public async Task<List<SeriesListViewModel>> GetSeriesListAsync(
			ClaimsPrincipal principal,
			string? search)
		{
			var userId = await GetUserIdAsync(principal);
			var isAdmin = await IsAdminAsync(principal);
			var query = _dbContext.Series.AsQueryable();

			if (!string.IsNullOrWhiteSpace(search))
			{
				var term = search.Trim();
				query = query.Where(series =>
					series.Title.Contains(term) ||
					series.Author.Contains(term) ||
					series.Publisher.Contains(term));
			}

			var seriesList = await query
				.Include(series => series.VolumeItems)
				.OrderBy(series => series.Title)
				.ToListAsync();

			return seriesList
				.Select(series =>
				{
					var storedCoverUrl = series.CoverUrl;
					if (string.IsNullOrWhiteSpace(storedCoverUrl))
					{
						storedCoverUrl = series.VolumeItems
							.Where(v => v.CoverUrl != null)
							.OrderBy(v => v.Number)
							.Select(v => v.CoverUrl)
							.FirstOrDefault();
					}

					return new SeriesListViewModel
					{
						Id = series.Id,
						Title = series.Title,
						Author = series.Author,
						Publisher = series.Publisher,
						Volumes = series.Volumes,
						IsOneShot = series.IsOneShot,
						CoverUrl = ToSasCoverUrl(storedCoverUrl),
						CanEdit = isAdmin
					};
				})
				.ToList();
		}

		public async Task<List<VolumeListViewModel>> GetVolumeListAsync(
			ClaimsPrincipal principal,
			Guid seriesId)
		{
			var userId = await GetUserIdAsync(principal);
			var isAdmin = await IsAdminAsync(principal);
			var seriesTitle = await _dbContext.Series
				.Where(series => series.Id == seriesId)
				.Select(series => series.Title)
				.SingleOrDefaultAsync();
			var volumes = await _dbContext.Volumes
				.Where(volume => volume.SeriesId == seriesId)
				.OrderBy(volume => volume.Number)
				.ToListAsync();

			return volumes
				.Select(volume => new VolumeListViewModel
				{
					Id = volume.Id,
					SeriesId = volume.SeriesId,
					SeriesTitle = seriesTitle ?? string.Empty,
					Number = volume.Number,
					CoverUrl = ToSasCoverUrl(volume.CoverUrl),
					ListPrice = volume.ListPrice,
					CanEdit = isAdmin
				})
				.ToList();
		}

		public Task<string?> GetSeriesTitleAsync(Guid seriesId)
		{
			return _dbContext.Series
				.Where(series => series.Id == seriesId)
				.Select(series => series.Title)
				.SingleOrDefaultAsync();
		}

		public async Task<bool> IsAdminAsync(ClaimsPrincipal principal)
		{
			var user = await _userManager.GetUserAsync(principal);
			return user != null && await _userManager.IsInRoleAsync(user, "Admin");
		}

		private string? ToSasCoverUrl(string? coverUrl)
		{
			if (string.IsNullOrWhiteSpace(coverUrl))
			{
				return null;
			}

			// link ngoài Azure thì giữ nguyên
			if (!Uri.TryCreate(coverUrl, UriKind.Absolute, out var uri) ||
				!uri.Host.EndsWith(".blob.core.windows.net"))
			{
				return coverUrl;
			}

			// /covers/series-volumes/abc.jpg -> "covers" + "series-volumes/abc.jpg"
			var parts = uri.AbsolutePath.TrimStart('/').Split('/', 2);
			if (parts.Length < 2)
			{
				return coverUrl;
			}

			return _fileStorageService.GenerateSasUrl(Uri.UnescapeDataString(parts[1]), parts[0]);
		}

		private async Task<(bool Success, string? CoverUrl, string? Error)> UploadCoverAsync(
			IFormFile? coverFile)
		{
			if (coverFile == null || coverFile.Length == 0)
			{
				return (true, null, null);
			}

			var validation = await CoverFileValidator.ValidateAsync(coverFile);
			if (!validation.IsValid)
			{
				return (false, null, validation.Error);
			}

			var extension = validation.ContentType switch
			{
				"image/jpeg" => ".jpg",
				"image/png" => ".png",
				"image/webp" => ".webp",
				_ => null
			};
			if (extension == null)
			{
				return (false, null, "Ảnh bìa phải có định dạng JPG, PNG hoặc WebP.");
			}

			var fileName = $"series-volumes/{Uuid7.NewUuid7().ToGuid():N}{extension}";
			await using var stream = coverFile.OpenReadStream();
			var coverUrl = await _fileStorageService.UploadFileAsync(
				stream,
				fileName,
				"covers",
				validation.ContentType!);
			return (true, coverUrl, null);
		}

		public async Task<bool> CreateSeriesAsync(ClaimsPrincipal principal, SeriesEditViewModel model)
		{
			OperationError = null;
			if (!await IsAdminAsync(principal))
			{
				return false;
			}

			var userId = await GetUserIdAsync(principal);
			if (userId == null)
			{
				return false;
			}

			model.Title = model.Title.Trim();
			var normalizedTitle = model.Title.ToUpperInvariant();
			var existingTitles = await _dbContext.Series
				.Select(series => series.Title)
				.ToListAsync();
			if (existingTitles.Any(title =>
				title.Trim().ToUpperInvariant() == normalizedTitle))
			{
				model.OperationError = "Tên bộ truyện đã tồn tại.";
				return false;
			}

			var coverUpload = await UploadCoverAsync(model.CoverFile);
			if (!coverUpload.Success)
			{
				model.CoverUploadError = coverUpload.Error;
				return false;
			}

			_dbContext.Series.Add(new Series
			{
				Title = model.Title,
				Author = model.Author,
				Publisher = model.Publisher,
				Volumes = model.Volumes,
				CreatedByUserId = userId.Value,
				CoverUrl = coverUpload.CoverUrl
			});
			await _dbContext.SaveChangesAsync();
			return true;
		}

		public async Task<SeriesEditViewModel?> GetSeriesForEditAsync(
			ClaimsPrincipal principal,
			Guid id)
		{
			if (!await IsAdminAsync(principal))
			{
				return null;
			}

			var series = await _dbContext.Series.FindAsync(id);
			if (series == null)
			{
				return null;
			}

			return new SeriesEditViewModel
			{
				Id = series.Id,
				Title = series.Title,
				Author = series.Author,
				Publisher = series.Publisher,
				Volumes = series.Volumes,
				CoverUrl = ToSasCoverUrl(series.CoverUrl)
			};
		}

		public async Task<bool> EditSeriesAsync(
			ClaimsPrincipal principal,
			SeriesEditViewModel model)
		{
			OperationError = null;
			if (!await IsAdminAsync(principal))
			{
				return false;
			}
			var series = await _dbContext.Series.FindAsync(model.Id);
			if (series == null)
			{
				return false;
			}

			model.Title = model.Title.Trim();
			var normalizedTitle = model.Title.ToUpperInvariant();
			var duplicateExists = await _dbContext.Series
				.Where(existing => existing.Id != model.Id)
				.Select(existing => existing.Title)
				.ToListAsync();
			if (duplicateExists.Any(title =>
				title.Trim().ToUpperInvariant() == normalizedTitle))
			{
				model.OperationError = "Tên bộ truyện đã tồn tại.";
				return false;
			}

			var coverUpload = await UploadCoverAsync(model.CoverFile);
			if (!coverUpload.Success)
			{
				model.CoverUploadError = coverUpload.Error;
				return false;
			}

			series.Title = model.Title;
			series.Author = model.Author;
			series.Publisher = model.Publisher;
			series.Volumes = model.Volumes;
			if (coverUpload.CoverUrl != null)
			{
				series.CoverUrl = coverUpload.CoverUrl;
			}
			await _dbContext.SaveChangesAsync();
			return true;
		}

		public async Task<bool> DeleteSeriesAsync(ClaimsPrincipal principal, Guid id)
		{
			OperationError = null;
			if (!await IsAdminAsync(principal))
			{
				return false;
			}

			var series = await _dbContext.Series
				.Include(item => item.VolumeItems)
				.FirstOrDefaultAsync(item => item.Id == id);
			if (series == null)
			{
				return false;
			}

			var volumeIds = series.VolumeItems.Select(volume => volume.Id).ToArray();
			if (await _dbContext.UserVolumes.AnyAsync(item =>
				volumeIds.Contains(item.VolumeId)))
			{
				OperationError = "Không thể xóa bộ truyện vì một hoặc nhiều người dùng đang lưu tập truyện này.";
				return false;
			}

			_dbContext.Series.Remove(series);
			await _dbContext.SaveChangesAsync();
			return true;
		}

		public async Task<bool> CreateVolumeAsync(ClaimsPrincipal principal, VolumeEditViewModel model)
		{
			if (!await IsAdminAsync(principal))
			{
				return false;
			}

			var userId = await GetUserIdAsync(principal);
			if (userId == null || !await _dbContext.Series.AnyAsync(series => series.Id == model.SeriesId))
			{
				return false;
			}

			if (await _dbContext.Volumes.AnyAsync(volume =>
				volume.SeriesId == model.SeriesId && volume.Number == model.Number))
			{
				return false;
			}

			var coverUpload = await UploadCoverAsync(model.CoverFile);
			if (!coverUpload.Success)
			{
				model.CoverUploadError = coverUpload.Error;
				return false;
			}

			_dbContext.Volumes.Add(new Volume
			{
				SeriesId = model.SeriesId,
				Number = model.Number,
				ListPrice = model.ListPrice,
				CreatedByUserId = userId.Value,
				CoverUrl = coverUpload.CoverUrl
			});
			await _dbContext.SaveChangesAsync();
			return true;
		}

		public async Task<VolumeEditViewModel?> GetVolumeForEditAsync(
			ClaimsPrincipal principal,
			Guid id)
		{
			if (!await IsAdminAsync(principal))
			{
				return null;
			}

			var volume = await _dbContext.Volumes.FindAsync(id);
			if (volume == null)
			{
				return null;
			}

			return new VolumeEditViewModel
			{
				Id = volume.Id,
				SeriesId = volume.SeriesId,
				Number = volume.Number,
				CoverUrl = ToSasCoverUrl(volume.CoverUrl),
				ListPrice = volume.ListPrice
			};
		}

		public async Task<bool> EditVolumeAsync(
			ClaimsPrincipal principal,
			VolumeEditViewModel model)
		{
			if (!await IsAdminAsync(principal))
			{
				return false;
			}

			var volume = await _dbContext.Volumes.FindAsync(model.Id);
			if (volume == null)
			{
				return false;
			}

			if (await _dbContext.Volumes.AnyAsync(item =>
				item.Id != model.Id &&
				item.SeriesId == model.SeriesId &&
				item.Number == model.Number))
			{
				return false;
			}

			var coverUpload = await UploadCoverAsync(model.CoverFile);
			if (!coverUpload.Success)
			{
				model.CoverUploadError = coverUpload.Error;
				return false;
			}

			volume.SeriesId = model.SeriesId;
			volume.Number = model.Number;
			if (coverUpload.CoverUrl != null)
			{
				volume.CoverUrl = coverUpload.CoverUrl;
			}
			volume.ListPrice = model.ListPrice;
			await _dbContext.SaveChangesAsync();
			return true;
		}

		public async Task<bool> DeleteVolumeAsync(ClaimsPrincipal principal, Guid id)
		{
			OperationError = null;
			if (!await IsAdminAsync(principal))
			{
				return false;
			}

			var volume = await _dbContext.Volumes.FindAsync(id);
			if (volume == null)
			{
				return false;
			}

			if (await _dbContext.UserVolumes.AnyAsync(item =>
				item.VolumeId == id))
			{
				OperationError = "Không thể xóa tập truyện vì đang có người dùng lưu trong thư viện hoặc danh sách muốn mua.";
				return false;
			}

			_dbContext.UserVolumes.RemoveRange(
				await _dbContext.UserVolumes.Where(item => item.VolumeId == id).ToListAsync());
			_dbContext.Volumes.Remove(volume);
			await _dbContext.SaveChangesAsync();
			return true;
		}
	}
}
