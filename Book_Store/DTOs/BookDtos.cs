namespace Book_Store.DTOs;

public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal FinalPrice { get; set; }
    public double AverageRating { get; set; }
    public int ReviewsCount { get; set; }
    public int StockQuantity { get; set; }
    public string CategoryName { get; set; } = null!;
    public string PublisherName { get; set; } = null!;
}

public class BookDetailsDto : BookDto
{
    public string? Description { get; set; }
    public int Year { get; set; }
    public string ASIN { get; set; } = null!;
}

public class BookQueryDto
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? PublisherId { get; set; }
    public int? Year { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Sort { get; set; }      // price_asc | price_desc | rating | newest
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

public class PagedResultDto<T>
{
    public IReadOnlyList<T> Items { get; set; } = new List<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}