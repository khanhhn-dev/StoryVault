using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoryVault.Services;

namespace StoryVault.Controllers
{
	[Authorize(Roles = "Admin")]
	public class AdminController : Controller
	{
		private readonly AdminService _adminService;

		public AdminController(AdminService adminService)
		{
			_adminService = adminService;
		}

		[HttpGet]
		public async Task<IActionResult> Index()
		{
			var overview = await _adminService.GetOverviewAsync();
			return View(overview);
		}
	}
}
