using Book_Store.DTOs;
using Book_Store.Models;

namespace Book_Store.Extensions;

public static class QueryExtensions
{
    public static IQueryable<BookDto> ToBookDto(this IQueryable<Book> query) =>
        query.Select(b => new BookDto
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

    public static IQueryable<OrderDto> ToOrderDto(this IQueryable<Order> query) =>
        query.Select(o => new OrderDto
        {
            Id = o.Id,
            OrderDate = o.OrderDate,
            Status = o.Status,
            Subtotal = o.Subtotal,
            DiscountAmount = o.DiscountAmount,
            Tax = o.Tax,
            ShippingCost = o.ShippingCost,
            Total = o.Total,
            CouponCode = o.CouponCode,
            ShippingAddress = o.ShippingAddress,
            Phone = o.Phone,
            Items = o.Items.Select(i => new OrderItemDto
            {
                BookId = i.BookId,
                Title = i.Book.Title,
                ImageUrl = i.Book.ImageUrl,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        });
}