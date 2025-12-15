using IdeaNest.Components.Pages;
using IdeaNest.Components.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace IdeaNest.Data
{
    public class ApplicationDbContext : IdentityDbContext<CurrentUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<BlogSettings> BlogSettings { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<BlogReaction> BlogReactions { get; set; }
        //public DbSet<Profile> Profiles { get; set; }
        public DbSet<NotificationPreferences> NotificationPreferences { get; set; }

        public DbSet<SiteSettings> SiteSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ✅ Tell EF Core to use JSONB for Metadata
            builder.Entity<CurrentUser>()
                   .Property(u => u.Metadata)
                   .HasColumnType("jsonb")
                   .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, (JsonSerializerOptions)null)!);

            //// ✅ Configure Profile relationship and keys
            //builder.Entity<Profile>()
            //    .HasKey(p => p.Id);

            //builder.Entity<Profile>()
            //    .HasOne(p => p.User)
            //    .WithOne()
            //    .HasForeignKey<Profile>(p => p.UserId)
            //    .IsRequired(false);


        }
    }
}
