using Microsoft.EntityFrameworkCore;
using Npgsql;
using TSP_LAB1.Data;
using TSP_LAB1.DTOs;
using TSP_LAB1.Interfaces;
using TSP_LAB1.Models;
using TSP_LAB1.Exceptions;

namespace TSP_LAB1.Services;

public sealed class CategoryService(ShopDbContext db)
    : ICategoryService
{
    public async Task<Category> CreateAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        // Privremeni test za HTTP 500
        

        if (request.ParentCategoryId.HasValue)
        {
            var parentExists = await db.Categories.AnyAsync(
                x => x.Id == request.ParentCategoryId.Value,
                cancellationToken);

            if (!parentExists)
            {
                throw new ParentCategoryNotFoundException(
                    request.ParentCategoryId.Value);
            }
        }

        var category = new Category
        {
            Name = request.Name,
            Slug = request.Slug,
            SortOrder = request.SortOrder!.Value,
            ParentCategoryId = request.ParentCategoryId
        };

        db.Categories.Add(category);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is PostgresException pg &&
            pg.SqlState == PostgresErrorCodes.UniqueViolation &&
            pg.ConstraintName == "IX_Categories_Slug")
        {
            throw new DuplicateCategorySlugException(
                request.Slug);
        }

        return category;
    }
}