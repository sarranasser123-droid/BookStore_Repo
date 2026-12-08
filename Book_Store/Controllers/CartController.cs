using System.Security.Claims;
using Book_Store.DTOs;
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
public class CartController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ICartService _cart;

    public CartController(IUnitOfWork uow, ICartService cart)
    {
        _uow = uow;
        _cart = cart;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<CartSummaryDto>> Get([FromQuery] string? coupon)
        => Ok(await _cart.GetSummaryAsync(UserId, coupon));

    [HttpGet("count")]
    public async Task<ActionResult<int>> Count() =>
        Ok(await _uow.Repository<CartItem>().Query().CountAsync(c => c.UserId == UserId));

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(AddToCartDto dto)
    {
        var book = await _uow.Repository<Book>().GetByIdAsync(dto.BookId);
        if (book is null) return NotFound("Book not found");

        var item = await _uow.Repository<CartItem>().Query()
            .FirstOrDefaultAsync(c => c.UserId == UserId && c.BookId == dto.BookId);

        var newQuantity = (item?.Quantity ?? 0) + dto.Quantity;
        if (newQuantity > book.StockQuantity)
            return BadRequest($"Only {book.StockQuantity} copies available");

        if (item is null)
            await _uow.Repository<CartItem>().AddAsync(
                new CartItem { UserId = UserId, BookId = dto.BookId, Quantity = dto.Quantity });
        else
            item.Quantity = newQuantity;

        await _uow.CompleteAsync();
        return Ok(await _cart.GetSummaryAsync(UserId, null));
    }

    [HttpPut("items/{bookId:int}")]
    public async Task<IActionResult> UpdateItem(int bookId, UpdateCartItemDto dto)
    {
        var item = await _uow.Repository<CartItem>().Query()
            .Include(c => c.Book)
            .FirstOrDefaultAsync(c => c.UserId == UserId && c.BookId == bookId);
        if (item is null) return NotFound();

        if (dto.Quantity > item.Book.StockQuantity)
            return BadRequest($"Only {item.Book.StockQuantity} copies available");

        item.Quantity = dto.Quantity;
        await _uow.CompleteAsync();
        return Ok(await _cart.GetSummaryAsync(UserId, null));
    }

    [HttpDelete("items/{bookId:int}")]
    public async Task<IActionResult> RemoveItem(int bookId)
    {
        var item = await _uow.Repository<CartItem>().Query()
            .FirstOrDefaultAsync(c => c.UserId == UserId && c.BookId == bookId);
        if (item is null) return NotFound();

        _uow.Repository<CartItem>().Delete(item);
        await _uow.CompleteAsync();
        return Ok(await _cart.GetSummaryAsync(UserId, null));
    }

    [HttpDelete]
    public async Task<IActionResult> Clear()
    {
        var items = await _uow.Repository<CartItem>().Query()
            .Where(c => c.UserId == UserId).ToListAsync();
        foreach (var item in items) _uow.Repository<CartItem>().Delete(item);

        await _uow.CompleteAsync();
        return NoContent();
    }
}