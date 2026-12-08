using System.Security.Claims;
using Book_Store.DTOs;
using Book_Store.Extensions;
using Book_Store.Models;
using Book_Store.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public WishlistController(IUnitOfWork uow) => _uow = uow;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<List<BookDto>>> Get()
    {
        var books = await _uow.Repository<WishlistItem>().Query()
            .AsNoTracking()
            .Where(w => w.UserId == UserId)
            .Select(w => w.Book)
            .ToBookDto()
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("count")]
    public async Task<ActionResult<int>> Count() =>
        Ok(await _uow.Repository<WishlistItem>().Query().CountAsync(w => w.UserId == UserId));

    [HttpPost("{bookId:int}")]
    public async Task<IActionResult> Add(int bookId)
    {
        var bookExists = await _uow.Repository<Book>().Query().AnyAsync(b => b.Id == bookId);
        if (!bookExists) return NotFound("Book not found");

        var alreadyAdded = await _uow.Repository<WishlistItem>().Query()
            .AnyAsync(w => w.UserId == UserId && w.BookId == bookId);
        if (alreadyAdded) return Conflict("Book is already in your wishlist");

        await _uow.Repository<WishlistItem>().AddAsync(new WishlistItem { UserId = UserId, BookId = bookId });
        await _uow.CompleteAsync();
        return NoContent();
    }

    [HttpDelete("{bookId:int}")]
    public async Task<IActionResult> Remove(int bookId)
    {
        var item = await _uow.Repository<WishlistItem>().Query()
            .FirstOrDefaultAsync(w => w.UserId == UserId && w.BookId == bookId);
        if (item is null) return NotFound();

        _uow.Repository<WishlistItem>().Delete(item);
        await _uow.CompleteAsync();
        return NoContent();
    }
}