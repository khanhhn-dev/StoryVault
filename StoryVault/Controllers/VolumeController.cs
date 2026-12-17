using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoryVault.Services;
using StoryVault.ViewModels;

namespace StoryVault.Controllers
{
	public class VolumeController : Controller
	{
		private readonly CatalogService _catalogService;

		public VolumeController(CatalogService catalogService)
		{
			_catalogService = catalogService;
		}

		[HttpGet]
		public async Task<IActionResult> Index(Guid seriesId)
		{
			if (seriesId == Guid.Empty)
			{
				return NotFound();
			}

			var volumes = await _catalogService.GetVolumeListAsync(User, seriesId);
			ViewBag.SeriesId = seriesId;
			ViewBag.SeriesTitle = await _catalogService.GetSeriesTitleAsync(seriesId);
			return View(volumes);
		}

		[Authorize(Roles = "Admin")]
		[HttpGet]
		public IActionResult Create(Guid seriesId)
		{
			return View(new VolumeEditViewModel { SeriesId = seriesId });
		}

		[Authorize(Roles = "Admin")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(VolumeEditViewModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			if (await _catalogService.CreateVolumeAsync(User, model))
			{
				return RedirectToAction(nameof(Index), new { seriesId = model.SeriesId });
			}

			if (!string.IsNullOrWhiteSpace(model.CoverUploadError))
			{
				ModelState.AddModelError(nameof(model.CoverFile), model.CoverUploadError);
				return View(model);
			}

			return BadRequest();
		}

		[Authorize(Roles = "Admin")]
		[HttpGet]
		public async Task<IActionResult> Edit(Guid id)
		{
			var model = await _catalogService.GetVolumeForEditAsync(User, id);
			return model == null ? Forbid() : View(model);
		}

		[Authorize(Roles = "Admin")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(VolumeEditViewModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			if (await _catalogService.EditVolumeAsync(User, model))
			{
				return RedirectToAction(nameof(Index), new { seriesId = model.SeriesId });
			}

			if (!string.IsNullOrWhiteSpace(model.CoverUploadError))
			{
				ModelState.AddModelError(nameof(model.CoverFile), model.CoverUploadError);
				return View(model);
			}

			return BadRequest();
		}

		[Authorize(Roles = "Admin")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(Guid id)
		{
			var volume = await _catalogService.GetVolumeForEditAsync(User, id);
			if (volume == null)
			{
				return NotFound();
			}

			if (await _catalogService.DeleteVolumeAsync(User, id))
			{
				return RedirectToAction(nameof(Index), new { seriesId = volume.SeriesId });
			}

			TempData["CatalogError"] = _catalogService.OperationError
				?? "Không thể xóa tập truyện.";
			return RedirectToAction(nameof(Index), new { seriesId = volume.SeriesId });
		}
	}
}
