using TSP_LAB1.DTOs;
using TSP_LAB1.Models;

namespace TSP_LAB1.Interfaces;

public interface ICategoryService
{
    Task<Category> CreateAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken);
}