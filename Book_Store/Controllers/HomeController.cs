using Book_Store.DTOs;
using Book_Store.Extensions;
using Book_Store.Models;
using Book_Store.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public HomeController(IUnitOfWork uow) => _uow = uow;

    [HttpGet("best-sellers")]
    public async Task<ActionResult<List<BookDto>>> BestSellers([FromQuery] int count = 8)
    {
        count = Math.Clamp(count, 1, 20);

        var books = await _uow.Repository<Book>().Query()
            .AsNoTracking()
            .OrderByDescending(b => b.OrderItems
                .Where(i => i.Order.Status != OrderStatus.Cancelled)
                .Sum(i => (int?)i.Quantity) ?? 0)
            .ThenBy(b => b.Id)
            .Take(count)
            .ToBookDto()
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("recommended")]
    public async Task<ActionResult<List<BookDto>>> Recommended([FromQuery] int count = 8)
    {
        count = Math.Clamp(count, 1, 20);

        var books = await _uow.Repository<Book>().Query()
            .AsNoTracking()
            .ToBookDto()
            .OrderByDescending(b => b.AverageRating)
            .ThenByDescending(b => b.ReviewsCount)
            .Take(count)
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("flash-sale")]
    public async Task<ActionResult<List<FlashSaleDto>>> FlashSale()
    {
        var now = DateTime.UtcNow;

        var sales = await _uow.Repository<FlashSale>().Query()
            .AsNoTracking()
            .Where(f => f.StartsAt <= now && f.EndsAt >= now && f.QuantityLeft > 0)
            .OrderBy(f => f.EndsAt)
            .Select(f => new FlashSaleDto
            {
                Id = f.Id,
                BookId = f.BookId,
                Title = f.Book.Title,
                ImageUrl = f.Book.ImageUrl,
                OriginalPrice = f.Book.Price,
                SalePrice = f.SalePrice,
                QuantityLeft = f.QuantityLeft,
                EndsAt = f.EndsAt
            })
            .ToListAsync();

        return Ok(sales);
    }
}