using classtask;
System.Console.WriteLine("Posts");
Post.CreatePost("Title1", "Description1", 1);
Post.CreatePost("Title2", "Description2", 2);
Post.CreatePost("Title3", "Description2", 3);

Post getByName = Post.GetPostByName("Title1")!;
System.Console.WriteLine("Get by name:");
System.Console.WriteLine($"Id: {getByName.Id}, Title: {getByName.Title}, Description: {getByName.Description}, CreatedAt: {getByName.CreatedAt}, CategoryId: {getByName.CategoryId}");

System.Console.WriteLine("Get list by date:");
List<Post> getByDate = Post.GetPostByDate(DateTime.Now);
foreach (var item in getByDate)
{
    System.Console.WriteLine($"Id: {item.Id}, Title: {item.Title}, Description: {item.Description}, CreatedAt: {item.CreatedAt}, CategoryId: {item.CategoryId}");
}

System.Console.WriteLine("Delete post");
Post.DeletePost(1);

System.Console.WriteLine("Get all posts:");
List<Post> getPosts = Post.GetPosts();
foreach (var item in getPosts)
{
    System.Console.WriteLine($"Id: {item.Id}, Title: {item.Title}, Description: {item.Description}, CreatedAt: {item.CreatedAt}, CategoryId: {item.CategoryId}");
}

System.Console.WriteLine();

System.Console.WriteLine("Categories");

System.Console.WriteLine("Posts");
Category.CreatedCategory("Sport");
Category.CreatedCategory("Programming");

System.Console.WriteLine("Category by name");
Category getCategoryByName = Category.GetCategoryByName("Sport")!;
System.Console.WriteLine($"Id: {getCategoryByName.Id}, Name: {getCategoryByName.Name}  CreatedAt: {getCategoryByName.CreatedAt}");

Category.DeleteCategory(2);

System.Console.WriteLine("Get all categories");
List<Category> getCategories = Category.GetCategories();
foreach (var item in getCategories)
{
    System.Console.WriteLine($"Id: {item.Id}, Name: {item.Name}  CreatedAt: {item.CreatedAt}");
}

