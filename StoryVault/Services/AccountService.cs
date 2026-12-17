using Microsoft.AspNetCore.Identity;
using StoryVault.Data.Identity;
using StoryVault.ViewModels;

namespace StoryVault.Services
{
	public class AccountService
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly SignInManager<ApplicationUser> _signInManager;

		public AccountService(
			UserManager<ApplicationUser> userManager,
			SignInManager<ApplicationUser> signInManager)
		{
			_userManager = userManager;
			_signInManager = signInManager;
		}

		public async Task<IdentityResult> RegisterAsync(RegisterViewModel model)
		{
			var user = new ApplicationUser
			{
				FullName = model.FullName,
				UserName = model.Email,
				Email = model.Email
			};

			var createResult = await _userManager.CreateAsync(user, model.Password);
			if (!createResult.Succeeded)
			{
				return createResult;
			}

			var roleResult = await _userManager.AddToRoleAsync(user, "User");
			if (!roleResult.Succeeded)
			{
				await _userManager.DeleteAsync(user);
				return roleResult;
			}

			return createResult;
		}

		public Task<SignInResult> LoginAsync(LoginViewModel model)
		{
			return _signInManager.PasswordSignInAsync(
				model.Email,
				model.Password,
				model.RememberMe,
				lockoutOnFailure: true);
		}

		public Task LogoutAsync()
		{
			return _signInManager.SignOutAsync();
		}
	}
}
