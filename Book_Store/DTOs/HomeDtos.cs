namespace Book_Store.DTOs;

public class FlashSaleDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string Title { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public decimal OriginalPrice { get; set; }
    public decimal SalePrice { get; set; }
    public int QuantityLeft { get; set; }
    public DateTime EndsAt { get; set; }
}