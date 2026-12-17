using Medo;
using Microsoft.AspNetCore.Identity;

namespace StoryVault.Data.Identity
{
	public class ApplicationRole : IdentityRole<Guid>
	{
		public ApplicationRole()
		{
			Id = Uuid7.NewUuid7().ToGuid();
		}

		public ApplicationRole(string roleName)
			: this()
		{
			Name = roleName;
			NormalizedName = roleName.ToUpperInvariant();
		}
	}
}
