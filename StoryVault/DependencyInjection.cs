using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoryVault.Common;
using StoryVault.Data;
using StoryVault.Data.Identity;
using System.Text.Json.Serialization;

namespace Microsoft.Extensions.DependencyInjection;
public static class DependencyInjection
{
	public static void AddInfrastructureServices(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton(TimeProvider.System);

		builder.Services.AddDbContext<StoryVaultDbContext>(options =>
		{
			options.UseNpgsql(
				 builder.Configuration["ConnectionStrings:DefaultConnection"]
			)
				   .UseSnakeCaseNamingConvention()
				   .EnableSensitiveDataLogging()
				   .EnableDetailedErrors();
			options.EnableSensitiveDataLogging();
			options.LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information);
		});

		builder.Services.AddDataProtection();
		builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
			.AddIdentityCookies();
		builder.Services.AddIdentityCore<ApplicationUser>(options =>
		{
			options.User.RequireUniqueEmail = true;
		})
		.AddRoles<IdentityRole<Guid>>()
		.AddEntityFrameworkStores<StoryVaultDbContext>()
		.AddSignInManager()
		.AddDefaultTokenProviders();

		builder.Services.AddScoped<StoryVault.Services.AccountService>();
		builder.Services.AddScoped<StoryVault.Services.CatalogService>();
		builder.Services.AddScoped<StoryVault.Services.LibraryService>();
		builder.Services.AddScoped<StoryVault.Services.AdminService>();

		builder.Services.AddScoped<IFileStorageService, AzureBlobStorageService>();

		builder.Services.Configure<JsonOptions>(options =>
		{
			options.JsonSerializerOptions.Converters
				.Add(new JsonStringEnumConverter());
		});
	}
}
