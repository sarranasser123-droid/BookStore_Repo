
namespace Book_Store.Models
{
    public class FlashSale
    {
        public int Id { get; set; }
        public decimal SalePrice { get; set; }
        public int QuantityLeft { get; set; }
        public DateTime StartsAt { get; set; }
        public DateTime EndsAt { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
    }
}
