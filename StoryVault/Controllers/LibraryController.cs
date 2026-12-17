using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoryVault.Models;
using StoryVault.Services;
using StoryVault.ViewModels;

namespace StoryVault.Controllers
{
	[Authorize]
	public class LibraryController : Controller
	{
		private readonly LibraryService _libraryService;

		public LibraryController(LibraryService libraryService)
		{
			_libraryService = libraryService;
		}

		[HttpGet]
		public async Task<IActionResult> Index()
		{
			if (User.IsInRole("Admin"))
			{
				return Forbid();
			}

			var items = await _libraryService.GetLibraryAsync(User);
			return View(items);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Add(Guid volumeId, UserVolumeStatus status)
		{
			if (!await _libraryService.AddAsync(User, volumeId, status))
			{
				return Forbid();
			}

			return RedirectToAction(nameof(Index));
		}

		[HttpGet]
		public async Task<IActionResult> Edit(Guid id)
		{
			var model = await _libraryService.GetEditAsync(User, id);
			return model == null ? Forbid() : View(model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(UserVolumeEditViewModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			return await _libraryService.UpdateAsync(User, model)
				? RedirectToAction(nameof(Index))
				: Forbid();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Remove(Guid id)
		{
			return await _libraryService.RemoveAsync(User, id)
				? RedirectToAction(nameof(Index))
				: Forbid();
		}
	}
}
