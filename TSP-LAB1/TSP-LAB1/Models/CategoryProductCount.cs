namespace TSP_LAB1.Models;

public sealed class CategoryProductCount
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public long ProductCount { get; set; }
}