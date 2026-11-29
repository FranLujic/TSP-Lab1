
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TSP_LAB1.DTOs;
using TSP_LAB1.Interfaces;

namespace TSP_LAB1.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public sealed class OrdersController(
    IOrderRepository orderRepository,
    IOrderService orderService,
    IAuthorizationService authorizationService)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<OrderResponse>>> GetAll(CancellationToken ct)
    {
        if (User.IsInRole("Admin"))
        {
            var result = await orderService.GetAllAsync(ct);
            return Ok(result);
        }

        var sub = User.FindFirstValue("sub");

        if (!Guid.TryParse(sub, out var userId))
            return Unauthorized();

        var orders = await orderRepository.GetAllAsync(ct);

        var userOrders = orders
            .Where(o => o.CustomerId == userId)
            .Select(o => new OrderResponse(
                o.Id,
                o.Description,
                o.Total,
                o.CreatedAt))
            .ToList();

        return Ok(userOrders);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponse>> GetById(int id, CancellationToken ct)
    {
        var order = await orderRepository.GetByIdAsync(id, ct);

        if (order is null)
            return NotFound();

        var authorizationResult = await authorizationService.AuthorizeAsync(
            User, order, "OrderOwner");

        if (!authorizationResult.Succeeded)
        {
            return Forbid();
        }

        var response = new OrderResponse(
            order.Id,
            order.Description,
            order.Total,
            order.CreatedAt);

        return Ok(response);
    }
}
