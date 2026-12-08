using System.ComponentModel.DataAnnotations;

namespace Book_Store.DTOs;

public class AddToCartDto
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }

    [Range(1, 20)]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemDto
{
    [Range(1, 20)]
    public int Quantity { get; set; }
}

public class CartItemDto
{
    public int BookId { get; set; }
    public string Title { get; set; } = null!;
    public string ASIN { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int StockQuantity { get; set; }
    public decimal LineTotal => Math.Round(UnitPrice * Quantity, 2);
}

public class CartSummaryDto
{
    public IReadOnlyList<CartItemDto> Items { get; set; } = new List<CartItemDto>();
    public decimal Subtotal { get; set; }
    public string? CouponCode { get; set; }
    public string? CouponMessage { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Tax { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal Total { get; set; }
}