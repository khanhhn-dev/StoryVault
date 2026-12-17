using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoryVault.Services;
using StoryVault.ViewModels;

namespace StoryVault.Controllers
{
	public class SeriesController : Controller
	{
		private readonly CatalogService _catalogService;

		public SeriesController(CatalogService catalogService)
		{
			_catalogService = catalogService;
		}

		[HttpGet]
		public async Task<IActionResult> Index(string? search)
		{
			var series = await _catalogService.GetSeriesListAsync(User, search);
			ViewBag.Search = search;
			return View(series);
		}

		[Authorize(Roles = "Admin")]
		[HttpGet]
		public IActionResult Create()
		{
			return View(new SeriesEditViewModel());
		}

		[Authorize(Roles = "Admin")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(SeriesEditViewModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			if (!await _catalogService.CreateSeriesAsync(User, model))
			{
				if (!string.IsNullOrWhiteSpace(model.CoverUploadError))
				{
					ModelState.AddModelError(nameof(model.CoverFile), model.CoverUploadError);
					return View(model);
				}
				if (!string.IsNullOrWhiteSpace(model.OperationError))
				{
					ModelState.AddModelError(nameof(model.Title), model.OperationError);
					return View(model);
				}
				return BadRequest();
			}

			return RedirectToAction(nameof(Index));
		}

		[Authorize(Roles = "Admin")]
		[HttpGet]
		public async Task<IActionResult> Edit(Guid id)
		{
			var model = await _catalogService.GetSeriesForEditAsync(User, id);
			return model == null ? Forbid() : View(model);
		}

		[Authorize(Roles = "Admin")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(SeriesEditViewModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			if (await _catalogService.EditSeriesAsync(User, model))
			{
				return RedirectToAction(nameof(Index));
			}

			if (!string.IsNullOrWhiteSpace(model.CoverUploadError))
			{
				ModelState.AddModelError(nameof(model.CoverFile), model.CoverUploadError);
				return View(model);
			}
			if (!string.IsNullOrWhiteSpace(model.OperationError))
			{
				ModelState.AddModelError(nameof(model.Title), model.OperationError);
				return View(model);
			}

			return BadRequest();
		}

		[Authorize(Roles = "Admin")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(Guid id)
		{
			if (await _catalogService.DeleteSeriesAsync(User, id))
			{
				return RedirectToAction(nameof(Index));
			}

			TempData["CatalogError"] = _catalogService.OperationError
				?? "Không thể xóa bộ truyện.";
			return RedirectToAction(nameof(Index));
		}
	}
}
