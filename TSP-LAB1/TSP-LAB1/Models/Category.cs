namespace TSP_LAB1.Models;

public sealed class Category
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Slug { get; set; }

    public int? ParentCategoryId { get; set; }

    public int SortOrder { get; set; }

    public Category? ParentCategory { get; set; }

    public ICollection<Category> Subcategories { get; set; }
        = new List<Category>();

    public ICollection<ProductCategory> ProductCategories { get; set; }
        = new List<ProductCategory>();
}