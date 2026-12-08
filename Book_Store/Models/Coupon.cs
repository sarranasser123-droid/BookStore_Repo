namespace Book_Store.Models
{
    public class Coupon
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public decimal DiscountPercentage { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
