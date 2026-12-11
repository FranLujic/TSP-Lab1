namespace TSP_LAB1.Models;

public sealed class ProductCategory
{
    public int ProductId { get; set; }

    public int CategoryId { get; set; }

    public Product Product { get; set; } = null!;

    public Category Category { get; set; } = null!;
}