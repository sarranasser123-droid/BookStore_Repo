using Book_Store.DTOs;
using Book_Store.Models;
using Book_Store.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public BooksController(IUnitOfWork uow) => _uow = uow;

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<BookDto>>> GetBooks([FromQuery] BookQueryDto q)
    {
        var page = Math.Max(q.Page, 1);
        var pageSize = Math.Clamp(q.PageSize, 1, 50);

        var query = _uow.Repository<Book>().Query().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(b => b.Title.Contains(q.Search) || b.Author.Contains(q.Search));

        if (q.CategoryId.HasValue)
            query = query.Where(b => b.CategoryId == q.CategoryId);

        if (q.PublisherId.HasValue)
            query = query.Where(b => b.PublisherId == q.PublisherId);

        if (q.Year.HasValue)
            query = query.Where(b => b.Year == q.Year);

        if (q.MinPrice.HasValue)
            query = query.Where(b => b.Price - b.Price * b.DiscountPercentage / 100 >= q.MinPrice);

        if (q.MaxPrice.HasValue)
            query = query.Where(b => b.Price - b.Price * b.DiscountPercentage / 100 <= q.MaxPrice);

        var totalCount = await query.CountAsync();

        var projected = query.Select(b => new BookDto
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            ImageUrl = b.ImageUrl,
            Price = b.Price,
            DiscountPercentage = b.DiscountPercentage,
            FinalPrice = b.Price - b.Price * b.DiscountPercentage / 100,
            AverageRating = b.Reviews.Average(r => (double?)r.Rating) ?? 0,
            ReviewsCount = b.Reviews.Count,
            StockQuantity = b.StockQuantity,
            CategoryName = b.Category.Name,
            PublisherName = b.Publisher.Name
        });

        projected = q.Sort switch
        {
            "price_asc" => projected.OrderBy(b => b.FinalPrice),
            "price_desc" => projected.OrderByDescending(b => b.FinalPrice),
            "rating" => projected.OrderByDescending(b => b.AverageRating),
            "newest" => projected.OrderByDescending(b => b.Id),
            _ => projected.OrderBy(b => b.Title)
        };

        var items = await projected
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedResultDto<BookDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDetailsDto>> GetBook(int id)
    {
        var book = await _uow.Repository<Book>().Query()
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BookDetailsDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Description = b.Description,
                Year = b.Year,
                ASIN = b.ASIN,
                ImageUrl = b.ImageUrl,
                Price = b.Price,
                DiscountPercentage = b.DiscountPercentage,
                FinalPrice = b.Price - b.Price * b.DiscountPercentage / 100,
                AverageRating = b.Reviews.Average(r => (double?)r.Rating) ?? 0,
                ReviewsCount = b.Reviews.Count,
                StockQuantity = b.StockQuantity,
                CategoryName = b.Category.Name,
                PublisherName = b.Publisher.Name
            })
            .FirstOrDefaultAsync();

        return book is null ? NotFound() : Ok(book);
    }
}