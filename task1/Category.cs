using System;

namespace classtask;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    private static List<Category> _categories = new();
    public static void CreatedCategory(string name)
    {
        int id = _categories.Count + 1;
        var category = new Category()
        {
            Id = id,
            Name = name,
            CreatedAt = DateTime.Now
        };
        _categories.Add(category);
    }
    public static List<Category> GetCategories()
    {
        return _categories;
    }
    public static Category? GetCategoryById(int id)
    {
        var getById = _categories.Find(c => c.Id == id);
        return getById;
    }
    public static Category? GetCategoryByName(string name)
    {
        var getByName = _categories.Find(c => c.Name == name);
        return getByName;
    }
    public static List<Category> GetCategoryByDate(DateTime date)
    {
        var getByDate = _categories.FindAll(c => c.CreatedAt.Date == date.Date);
        return getByDate;
    }
    public static void DeleteCategory(int id)
    {
        var getById = GetCategoryById(id);
        _categories.Remove(getById!); 
    }
}
