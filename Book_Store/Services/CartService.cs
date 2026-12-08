using Book_Store.DTOs;
using Book_Store.Models;
using Book_Store.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Services;

public interface ICartService
{
    Task<CartSummaryDto> GetSummaryAsync(string userId, string? couponCode);
}

public class CartService : ICartService
{
    private readonly IUnitOfWork _uow;
    private readonly IConfiguration _config;

    public CartService(IUnitOfWork uow, IConfiguration config)
    {
        _uow = uow;
        _config = config;
    }

    public async Task<CartSummaryDto> GetSummaryAsync(string userId, string? couponCode)
    {
        var items = await _uow.Repository<CartItem>().Query()
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .Select(c => new CartItemDto
            {
                BookId = c.BookId,
                Title = c.Book.Title,
                ASIN = c.Book.ASIN,
                ImageUrl = c.Book.ImageUrl,
                UnitPrice = c.Book.Price - c.Book.Price * c.Book.DiscountPercentage / 100,
                Quantity = c.Quantity,
                StockQuantity = c.Book.StockQuantity
            })
            .ToListAsync();

        var subtotal = items.Sum(i => i.LineTotal);

        decimal discountPercentage = 0;
        string? appliedCode = null;
        string? couponMessage = null;

        if (!string.IsNullOrWhiteSpace(couponCode))
        {
            var coupon = await _uow.Repository<Coupon>().Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Code == couponCode
                                          && c.IsActive
                                          && (c.ExpiresAt == null || c.ExpiresAt > DateTime.UtcNow));
            if (coupon is null)
            {
                couponMessage = "Invalid or expired coupon";
            }
            else
            {
                discountPercentage = coupon.DiscountPercentage;
                appliedCode = coupon.Code;
            }
        }

        var discount = Math.Round(subtotal * discountPercentage / 100, 2);
        var taxable = subtotal - discount;
        var tax = Math.Round(taxable * _config.GetValue<decimal>("Pricing:TaxRate"), 2);

        var shipping = 0m;
        if (items.Count > 0 && taxable < _config.GetValue<decimal>("Pricing:FreeShippingOver"))
            shipping = _config.GetValue<decimal>("Pricing:ShippingCost");

        return new CartSummaryDto
        {
            Items = items,
            Subtotal = subtotal,
            CouponCode = appliedCode,
            CouponMessage = couponMessage,
            DiscountAmount = discount,
            Tax = tax,
            ShippingCost = shipping,
            Total = taxable + tax + shipping
        };
    }
}