using Medo;
using Microsoft.AspNetCore.Identity;

namespace StoryVault.Data.Identity
{
	public class ApplicationUser : IdentityUser<Guid>
	{
		public ApplicationUser()
		{
			Id = Uuid7.NewUuid7().ToGuid();
		}

		public string? FullName { get; set; }
		public string? ImageUrl { get; set; }
	}
}
