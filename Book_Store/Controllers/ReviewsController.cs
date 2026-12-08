using System.Security.Claims;
using Book_Store.DTOs;
using Book_Store.Models;
using Book_Store.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Controllers;

[ApiController]
[Route("api/books/{bookId:int}/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public ReviewsController(IUnitOfWork uow) => _uow = uow;

    [HttpGet]
    public async Task<IActionResult> GetReviews(int bookId)
    {
        var bookExists = await _uow.Repository<Book>().Query().AnyAsync(b => b.Id == bookId);
        if (!bookExists) return NotFound("Book not found");

        var reviews = await _uow.Repository<Review>().Query()
            .AsNoTracking()
            .Where(r => r.BookId == bookId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                UserName = r.User.FirstName + " " + r.User.LastName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return Ok(reviews);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddReview(int bookId, CreateReviewDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var bookExists = await _uow.Repository<Book>().Query().AnyAsync(b => b.Id == bookId);
        if (!bookExists) return NotFound("Book not found");

        var alreadyReviewed = await _uow.Repository<Review>().Query()
            .AnyAsync(r => r.BookId == bookId && r.UserId == userId);
        if (alreadyReviewed) return Conflict("You already reviewed this book");

        await _uow.Repository<Review>().AddAsync(new Review
        {
            BookId = bookId,
            UserId = userId,
            Rating = dto.Rating,
            Comment = dto.Comment
        });
        await _uow.CompleteAsync();

        return StatusCode(StatusCodes.Status201Created);
    }
}