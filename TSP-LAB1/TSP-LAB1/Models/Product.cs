namespace TSP_LAB1.Models;

public sealed class Product
{
    public int Id { get; set; }

    public required string Name { get; set; }
    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public bool IsActive { get; set; } = true;



    public ICollection<ProductCategory> ProductCategories { get; set; }
        = new List<ProductCategory>();
}