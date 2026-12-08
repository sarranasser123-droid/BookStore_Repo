using Book_Store.DTOs;
using Book_Store.Extensions;
using Book_Store.Models;
using Book_Store.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Services;

public interface IOrderService
{
    Task<(OrderDto? Order, string? Error)> CheckoutAsync(string userId, CheckoutDto dto);
    Task<(bool Found, string? Error)> CancelAsync(string userId, int orderId);
}

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _uow;
    private readonly ICartService _cart;

    public OrderService(IUnitOfWork uow, ICartService cart)
    {
        _uow = uow;
        _cart = cart;
    }

    public async Task<(OrderDto? Order, string? Error)> CheckoutAsync(string userId, CheckoutDto dto)
    {
        var cartItems = await _uow.Repository<CartItem>().Query()
            .Include(c => c.Book)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        if (cartItems.Count == 0)
            return (null, "Cart is empty");

        foreach (var item in cartItems)
        {
            if (item.Quantity > item.Book.StockQuantity)
                return (null, $"Only {item.Book.StockQuantity} copies of '{item.Book.Title}' available");
        }

        // same pricing logic used in the cart, so totals always match
        var summary = await _cart.GetSummaryAsync(userId, dto.CouponCode);
        if (!string.IsNullOrWhiteSpace(dto.CouponCode) && summary.CouponCode is null)
            return (null, summary.CouponMessage);

        var order = new Order
        {
            UserId = userId,
            ShippingAddress = dto.ShippingAddress,
            Phone = dto.Phone,
            Subtotal = summary.Subtotal,
            DiscountAmount = summary.DiscountAmount,
            Tax = summary.Tax,
            ShippingCost = summary.ShippingCost,
            Total = summary.Total,
            CouponCode = summary.CouponCode,
            Items = cartItems.Select(c => new OrderItem
            {
                BookId = c.BookId,
                Quantity = c.Quantity,
                UnitPrice = Math.Round(c.Book.Price - c.Book.Price * c.Book.DiscountPercentage / 100, 2)
            }).ToList()
        };

        foreach (var item in cartItems)
        {
            item.Book.StockQuantity -= item.Quantity;
            _uow.Repository<CartItem>().Delete(item);
        }

        await _uow.Repository<Order>().AddAsync(order);
        await _uow.CompleteAsync();   // everything saved together, or nothing

        var result = await _uow.Repository<Order>().Query()
            .AsNoTracking()
            .Where(o => o.Id == order.Id)
            .ToOrderDto()
            .FirstAsync();

        return (result, null);
    }

    public async Task<(bool Found, string? Error)> CancelAsync(string userId, int orderId)
    {
        var order = await _uow.Repository<Order>().Query()
            .Include(o => o.Items).ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order is null) return (false, null);
        if (order.Status != OrderStatus.Pending)
            return (true, "Only pending orders can be cancelled");

        order.Status = OrderStatus.Cancelled;
        foreach (var item in order.Items)
            item.Book.StockQuantity += item.Quantity;   // return the books to stock

        await _uow.CompleteAsync();
        return (true, null);
    }
}