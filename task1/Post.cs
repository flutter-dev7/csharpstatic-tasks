using System;

namespace classtask;

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int CategoryId { get; set; }
    private static List<Post> _posts = new();
    public static void CreatePost(string title, string description, int categoryId)
    {
        int id = _posts.Count + 1;
        var post = new Post()
        {
            Id = id,
            Title = title,
            Description = description,
            CreatedAt = DateTime.Now,
            CategoryId = categoryId
        };
        _posts.Add(post);
    }
    public static List<Post> GetPosts()
    {
        return _posts;
    }
    public static Post? GetPostById(int id)
    {
        var getPostById = _posts.Find(p => p.Id == id);
        return getPostById;
    }
    public static Post? GetPostByName(string name)
    {
        var getPostByName = _posts.Find(p => p.Title == name);
        return getPostByName;
    }
    public static List<Post> GetPostByDate(DateTime date)
    {
        var getPostByDate = _posts.FindAll(p => p.CreatedAt.Date == date.Date);
        return getPostByDate;
    }
    public static List<Post> GetPostsByCategoryId(int id)
    {
        var getPostsByCategoryId = _posts.FindAll(p => p.CategoryId == id).ToList();
        return getPostsByCategoryId;
    }
    public static void DeletePost(int id)
    {
        var getPostById = GetPostById(id);
        _posts.Remove(getPostById!);
    }

}
