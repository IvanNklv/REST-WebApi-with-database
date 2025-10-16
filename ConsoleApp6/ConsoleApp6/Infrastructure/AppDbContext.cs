using Microsoft.EntityFrameworkCore;
using ConsoleApp6.Domain;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ConsoleApp6.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<PostTag> PostTags => Set<PostTag>();

    protected override void OnModelCreating(ModelBuilder b)
    {
      
        b.Entity<PostTag>().HasKey(pt => new { pt.PostId, pt.TagId });


        b.Entity<User>()
            .HasOne(u => u.Profile)
            .WithOne(p => p.User!)
            .HasForeignKey<Profile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<Post>()
            .HasOne(p => p.User)
            .WithMany(u => u.Posts)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<User>().HasIndex(u => u.Email).IsUnique();
    }
}
