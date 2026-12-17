using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StoryVault.Data.Identity;
using StoryVault.Models;

namespace StoryVault.Data
{
	public class StoryVaultDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
	{
		public StoryVaultDbContext()
		{

		}

		public StoryVaultDbContext(DbContextOptions<StoryVaultDbContext> options, IHttpContextAccessor httpContextAccessor)
			: base(options)
		{
		}

		public DbSet<Series> Series { get; set; }
		public DbSet<Volume> Volumes { get; set; }
		public DbSet<UserVolume> UserVolumes { get; set; }

		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);

			builder.Entity<IdentityRole<Guid>>().HasData(
				new IdentityRole<Guid>
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
					Name = "Admin",
					NormalizedName = "ADMIN",
					ConcurrencyStamp = "admin-role-concurrency-stamp"
				},
				new IdentityRole<Guid>
				{
					Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
					Name = "User",
					NormalizedName = "USER",
					ConcurrencyStamp = "user-role-concurrency-stamp"
				});

			builder.Entity<Series>(entity =>
			{
				entity.ToTable("series");
				entity.HasKey(series => series.Id);
				entity.Property(series => series.Title).IsRequired();
				entity.Property(series => series.Author).IsRequired();
				entity.Property(series => series.Publisher).IsRequired();
				entity.Property(series => series.CreatedByUserId).IsRequired();
				entity.Property(series => series.Volumes).IsRequired();
				entity.Property(series => series.CoverUrl).HasMaxLength(2048);  
				entity.Property(series => series.IsOneShot).IsRequired();
			});

			builder.Entity<Volume>(entity =>
			{
				entity.ToTable("volumes");
				entity.HasKey(volume => volume.Id); 
				entity.Property(volume => volume.CoverUrl).HasMaxLength(2048);
				entity.Property(volume => volume.ListPrice).HasPrecision(18, 2);
				entity.Property(volume => volume.CreatedByUserId).IsRequired();
				entity.HasIndex(volume => new { volume.SeriesId, volume.Number })
					.IsUnique()
					.AreNullsDistinct(false);                                
				entity.HasOne(volume => volume.Series)
					.WithMany(series => series.VolumeItems)
					.HasForeignKey(volume => volume.SeriesId)
					.OnDelete(DeleteBehavior.Cascade);
			});

			builder.Entity<UserVolume>(entity =>
			{
				entity.ToTable("user_volumes");
				entity.HasKey(userVolume => userVolume.Id);
				entity.Property(userVolume => userVolume.Status)
					.HasConversion<string>()
					.HasMaxLength(20);
				entity.Property(userVolume => userVolume.PaidPrice).HasPrecision(18, 2);
				entity.HasIndex(userVolume => new { userVolume.UserId, userVolume.VolumeId }).IsUnique();
				entity.HasOne(userVolume => userVolume.Volume)
					.WithMany(volume => volume.UserVolumes)
					.HasForeignKey(userVolume => userVolume.VolumeId)
					.OnDelete(DeleteBehavior.Cascade);
			});
		}
	}
}
