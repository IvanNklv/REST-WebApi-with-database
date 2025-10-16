using ConsoleApp6.Domain;              
using Microsoft.EntityFrameworkCore;
namespace ConsoleApp6.Infrastructure;

public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        if (db.Users.Any()) return;

        var users = Enumerable.Range(1, 15).Select(i =>
            new User
            {
                Name = $"User{i}",
                Email = $"user{i}@mail.local",
                Profile = new Profile
                {
                    Bio = $"Bio of user {i}",
                    BirthDate = DateTime.UtcNow.AddYears(-18 - i)
                }
            }).ToList();

        db.Users.AddRange(users);
        db.SaveChanges();

        var tags = new List<Tag> {
            new() { Name = "fun" }, new() { Name = "music" },
            new() { Name = "photo" }, new() { Name = "sport" }, new() { Name = "news" }
        };
        db.Tags.AddRange(tags);
        db.SaveChanges();

        var rnd = new Random();
        var posts = new List<Post>();

        foreach (var u in users)
        {
            for (int i = 1; i <= 2; i++)
            {
                var p = new Post { Text = $"Post {i} from {u.Name}", UserId = u.Id };

                var chosenTags = tags.OrderBy(_ => rnd.Next()).Take(2).ToList();
                foreach (var t in chosenTags)
                    p.PostTags.Add(new PostTag { Post = p, Tag = t });

                posts.Add(p);
            }
        }

        db.Posts.AddRange(posts);
        db.SaveChanges();
    }
}
