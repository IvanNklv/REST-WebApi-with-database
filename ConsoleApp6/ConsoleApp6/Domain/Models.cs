namespace ConsoleApp6.Domain;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public Profile? Profile { get; set; }          // 1:1
    public List<Post> Posts { get; set; } = new();  // 1:many
}

public class Profile
{
    public int Id { get; set; }
    public string Bio { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
}

public class Post
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public int UserId { get; set; }                 // many:1
    public User? User { get; set; }
    public List<PostTag> PostTags { get; set; } = new(); // many:many
}

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<PostTag> PostTags { get; set; } = new();
}

public class PostTag
{
    public int PostId { get; set; }
    public Post? Post { get; set; }
    public int TagId { get; set; }
    public Tag? Tag { get; set; }
}
