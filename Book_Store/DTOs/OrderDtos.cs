using System.ComponentModel.DataAnnotations;
using Book_Store.Models;

namespace Book_Store.DTOs;

public class CheckoutDto
{
    [Required, StringLength(250)]
    public string ShippingAddress { get; set; } = null!;

    [Required, Phone]
    public string Phone { get; set; } = null!;

    public string? CouponCode { get; set; }
}

public class OrderItemDto
{
    public int BookId { get; set; }
    public string Title { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal => Math.Round(UnitPrice * Quantity, 2);
}

public class OrderDto
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Tax { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal Total { get; set; }
    public string? CouponCode { get; set; }
    public string ShippingAddress { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public List<OrderItemDto> Items { get; set; } = new();
}