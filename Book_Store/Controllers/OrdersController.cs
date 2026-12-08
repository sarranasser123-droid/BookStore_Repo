using System.Security.Claims;
using Book_Store.DTOs;
using Book_Store.Extensions;
using Book_Store.Models;
using Book_Store.Repositories;
using Book_Store.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IOrderService _orders;

    public OrdersController(IUnitOfWork uow, IOrderService orders)
    {
        _uow = uow;
        _orders = orders;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(CheckoutDto dto)
    {
        var (order, error) = await _orders.CheckoutAsync(UserId, dto);
        if (order is null) return BadRequest(error);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderDto>>> GetMyOrders([FromQuery] string? tab)
    {
        var query = _uow.Repository<Order>().Query()
            .AsNoTracking()
            .Where(o => o.UserId == UserId);

        query = tab?.ToLower() switch
        {
            "inprogress" => query.Where(o => o.Status == OrderStatus.Pending
                                          || o.Status == OrderStatus.Processing
                                          || o.Status == OrderStatus.Shipped),
            "completed" => query.Where(o => o.Status == OrderStatus.Delivered),
            "canceled" => query.Where(o => o.Status == OrderStatus.Cancelled),
            _ => query
        };

        var orders = await query
            .OrderByDescending(o => o.OrderDate)
            .ToOrderDto()
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        var order = await _uow.Repository<Order>().Query()
            .AsNoTracking()
            .Where(o => o.Id == id && o.UserId == UserId)
            .ToOrderDto()
            .FirstOrDefaultAsync();

        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var (found, error) = await _orders.CancelAsync(UserId, id);
        if (!found) return NotFound();
        if (error is not null) return BadRequest(error);
        return NoContent();
    }
}