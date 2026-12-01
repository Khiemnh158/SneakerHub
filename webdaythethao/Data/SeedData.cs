using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using webdaythethao.Models;
namespace webdaythethao.Data;

public static class SeedData
{
    private sealed record CatalogEntry(string Name, string Code, string Slug, string Brand, string Category,
        string Gender, string Color, string ColorHex, decimal Price, string[] Images, string Source, string? Fit = null);

    public static async Task InitializeAsync(ApplicationDbContext db)
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "Data");
        var catalog = JsonSerializer.Deserialize<CatalogEntry[]>(await File.ReadAllTextAsync(Path.Combine(directory, "customer-catalog.json")))!;
        var legacySlugs = JsonSerializer.Deserialize<string[]>(await File.ReadAllTextAsync(Path.Combine(directory, "legacy-demo-slugs.json")))!;
        // No deletion of historical products, carts, orders or variant IDs.
        await using var transaction = await db.Database.BeginTransactionAsync();
        var catalogSlugs = catalog.Select(x => x.Slug).ToArray();
        var firstInstall = !await db.Products.AnyAsync(p => catalogSlugs.Contains(p.Slug));
        foreach (var name in new[] { "Nike", "Adidas" })
            if (!await db.Brands.AnyAsync(b => b.Name == name)) db.Brands.Add(new Brand { Name = name, Slug = name.ToLowerInvariant() });
        var categoryDefs = new[] { ("Lifestyle", "lifestyle"), ("Chạy bộ", "running"), ("Bóng đá", "football"), ("Bóng rổ", "basketball"), ("Training", "training"), ("Outdoor", "outdoor") };
        for (var i = 0; i < categoryDefs.Length; i++)
            if (!await db.Categories.AnyAsync(c => c.Slug == categoryDefs[i].Item2)) db.Categories.Add(new Category { Name = categoryDefs[i].Item1, Slug = categoryDefs[i].Item2, DisplayOrder = i });
        await db.SaveChangesAsync();
        var brands = await db.Brands.ToDictionaryAsync(b => b.Name);
        var categories = await db.Categories.ToDictionaryAsync(c => c.Slug);
        foreach (var item in catalog)
        {
            // Subsequent price, availability and stock edits survive startup.
            if (await db.Products.AnyAsync(p => p.Slug == item.Slug)) continue;
            var color = item.Color.Length > 50 ? item.Color[..47] + "..." : item.Color;
            var gender = Enum.Parse<ProductGender>(item.Gender);
            var product = new Product
            {
                Name = item.Name, Slug = item.Slug, BrandId = brands[item.Brand].Id, CategoryId = categories[item.Category].Id,
                Gender = gender, Sport = item.Category switch { "running"=>"Running", "training"=>"Training", "football"=>"Football", "basketball"=>"Basketball", "outdoor"=>"Outdoor", _=>"Lifestyle" }, BasePrice = item.Price,
                ShortDescription = $"{item.Code} · {item.Color}",
                Description = $"{item.Name}. {item.Fit} Mã phối màu: {item.Code}. Phối màu: {item.Color}. Đối chiếu số đo chân với bảng kích cỡ trước khi chọn size.",
                IsFeatured = true, IsNew = true, IsBestSeller = false
            };
            var sizes = gender == ProductGender.TreEm ? new[] { "28", "29", "30", "31", "32", "33", "34", "35" }
                : gender == ProductGender.Nu ? new[] { "36", "37", "38", "39", "40" } : new[] { "39", "40", "41", "42", "43", "44" };
            foreach (var size in sizes)
                product.Variants.Add(new ProductVariant { ColorName = color, ColorHex = item.ColorHex, Size = size, Sku = $"{item.Code}-{size}", StockQuantity = 8 });
            for (var i = 0; i < item.Images.Length; i++)
                product.Images.Add(new ProductImage { ImageUrl = item.Images[i], ColorName = color, AltText = $"{item.Name} · {item.Code} · góc {i + 1}", DisplayOrder = i, IsPrimary = i == 0 });
            db.Products.Add(product);
        }
        // Retire only the known, incorrectly illustrated original demo catalog.
        if (firstInstall)
        {
            var legacy = await db.Products.Where(p => legacySlugs.Contains(p.Slug)).ToListAsync();
            foreach (var product in legacy) product.IsActive = false;
        }
        if (!await db.Vouchers.AnyAsync(v => v.Code == "WELCOME10"))
            db.Vouchers.Add(new Voucher { Code = "WELCOME10", Description = "Giảm 10% cho đơn từ 1.000.000đ", DiscountType = DiscountType.Percentage, DiscountValue = 10, MinOrderValue = 1000000, MaxDiscountAmount = 500000, StartAt = DateTime.UtcNow.AddDays(-1), EndAt = DateTime.UtcNow.AddYears(1), MaxUses = 1000 });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
