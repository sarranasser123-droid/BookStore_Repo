using Book_Store.Models;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (await context.Books.AnyAsync()) return;   // seed once only

            var business = new Category { Name = "Business" };
            var kids = new Category { Name = "Kids" };
            var art = new Category { Name = "Art" };
            var history = new Category { Name = "History" };

            var avery = new Publisher { Name = "Avery" };
            var crown = new Publisher { Name = "Crown Business" };
            var philomel = new Publisher { Name = "Philomel Books" };
            var phaidon = new Publisher { Name = "Phaidon Press" };
            var harper = new Publisher { Name = "Harper" };

            var books = new List<Book>
        {
            new() { Title = "Atomic Habits", Author = "James Clear", Year = 2018, ASIN = "B000000001",
                    Price = 20m, DiscountPercentage = 10, StockQuantity = 50,
                    Description = "Small changes, remarkable results.",
                    Category = business, Publisher = avery },
            new() { Title = "Zero to One", Author = "Peter Thiel", Year = 2014, ASIN = "B000000002",
                    Price = 18m, DiscountPercentage = 0, StockQuantity = 30,
                    Description = "Notes on startups.",
                    Category = business, Publisher = crown },
            new() { Title = "The Lean Startup", Author = "Eric Ries", Year = 2011, ASIN = "B000000003",
                    Price = 22m, DiscountPercentage = 15, StockQuantity = 25,
                    Description = "How constant innovation creates successful businesses.",
                    Category = business, Publisher = crown },
            new() { Title = "The Very Hungry Caterpillar", Author = "Eric Carle", Year = 1969, ASIN = "B000000004",
                    Price = 9m, DiscountPercentage = 0, StockQuantity = 80,
                    Description = "A classic picture book for kids.",
                    Category = kids, Publisher = philomel },
            new() { Title = "The Story of Art", Author = "E. H. Gombrich", Year = 1950, ASIN = "B000000005",
                    Price = 35m, DiscountPercentage = 20, StockQuantity = 15,
                    Description = "A history of art from cave paintings to today.",
                    Category = art, Publisher = phaidon },
            new() { Title = "Sapiens", Author = "Yuval Noah Harari", Year = 2011, ASIN = "B000000006",
                    Price = 25m, DiscountPercentage = 5, StockQuantity = 40,
                    Description = "A brief history of humankind.",
                    Category = history, Publisher = harper },
        };

            context.Books.AddRange(books);   // EF also inserts the related Categories/Publishers

            context.Coupons.Add(new Coupon { Code = "Ne212", DiscountPercentage = 25 });

            context.FlashSales.Add(new FlashSale
            {
                Book = books[0],
                SalePrice = 12m,
                QuantityLeft = 20,
                StartsAt = DateTime.UtcNow,
                EndsAt = DateTime.UtcNow.AddDays(3)
            });

            await context.SaveChangesAsync();
        }
    }
}
