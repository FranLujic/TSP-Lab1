using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TSP_LAB1.Data;

namespace TSP_LAB1.Controllers;

[ApiController]
[Route("api/categories")]
[Authorize(Roles = "Admin")]
public sealed class CategoriesController(
    ShopDbContext db)
    : ControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(
        CancellationToken cancellationToken)
    {
        var summary = await db.CategoryProductCounts
            .AsNoTracking()
            .OrderBy(x => x.CategoryId)
            .ToListAsync(cancellationToken);

        return Ok(summary);
    }
}