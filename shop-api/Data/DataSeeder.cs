using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace ShopApi.Data;

public static class DataSeeder
{
    private class Root { public List<JsonElement> Products { get; set; } = new(); }

    public static async Task SeedAsync(AppDb db)
    {
        if (await db.Products.AnyAsync()) return;

        var path = Path.Combine(AppContext.BaseDirectory, "Data", "products.json");
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var root = JsonSerializer.Deserialize<Root>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (root?.Products is null) return;

        foreach (var node in root.Products)
        {
            try
            {
                // Reviews
                var reviews = new List<Review>();
                if (node.TryGetProperty("reviews", out var reviewsEl) &&
                    reviewsEl.ValueKind == JsonValueKind.Array)
                {
                    foreach (var revEl in reviewsEl.EnumerateArray())
                    {
                        var hasRating  = revEl.TryGetProperty("rating", out var ratingEl);
                        var hasComment = revEl.TryGetProperty("comment", out var commentEl);
                        var hasDate    = revEl.TryGetProperty("date", out var dateEl);
                        var hasName    = revEl.TryGetProperty("reviewerName", out var nameEl);
                        var hasEmail   = revEl.TryGetProperty("reviewerEmail", out var emailEl);

                        reviews.Add(new Review
                        {
                            Rating        = hasRating  ? ratingEl.GetDouble() : 0,
                            Comment       = hasComment ? (commentEl.GetString() ?? "") : "",
                            Date          = hasDate    ? (dateEl.GetString() ?? "") : "",
                            ReviewerName  = hasName    ? (nameEl.GetString() ?? "") : "",
                            ReviewerEmail = hasEmail   ? (emailEl.GetString() ?? "") : ""
                        });
                    }
                }

                // Images
                var images = new List<string>();
                if (node.TryGetProperty("images", out var imagesEl) &&
                    imagesEl.ValueKind == JsonValueKind.Array)
                {
                    foreach (var imgEl in imagesEl.EnumerateArray())
                    {
                        var url = imgEl.GetString();
                        if (!string.IsNullOrWhiteSpace(url)) images.Add(url!);
                    }
                }

                // Dimensions (no variable shadowing)
                Dimensions? dims = null;
                if (node.TryGetProperty("dimensions", out var dimsEl) &&
                    dimsEl.ValueKind == JsonValueKind.Object)
                {
                    var hasWidth  = dimsEl.TryGetProperty("width",  out var widthEl);
                    var hasHeight = dimsEl.TryGetProperty("height", out var heightEl);
                    var hasDepth  = dimsEl.TryGetProperty("depth",  out var depthEl);

                    dims = new Dimensions
                    {
                        Width  = hasWidth  ? widthEl.GetDouble()  : 0,
                        Height = hasHeight ? heightEl.GetDouble() : 0,
                        Depth  = hasDepth  ? depthEl.GetDouble()  : 0
                    };
                }

                // Core props
                var id          = node.GetProperty("id").GetInt32();
                var title       = node.GetProperty("title").GetString() ?? "";
                var description = node.TryGetProperty("description", out var descEl) ? (descEl.GetString() ?? "") : "";
                var category    = node.TryGetProperty("category", out var catEl) ? (catEl.GetString() ?? "") : "";
                var price       = node.GetProperty("price").GetDecimal();
                var stock       = node.GetProperty("stock").GetInt32();
                var brand       = node.TryGetProperty("brand", out var brandEl) ? (brandEl.GetString() ?? "") : "";
                var sku         = node.TryGetProperty("sku", out var skuEl) ? (skuEl.GetString() ?? "") : "";
                var thumbnail   = node.TryGetProperty("thumbnail", out var thumbEl) ? (thumbEl.GetString() ?? "") : "";
                var discount    = node.TryGetProperty("discountPercentage", out var discEl) ? discEl.GetDouble() : (double?)null;

                double rating = 0;
                if (node.TryGetProperty("rating", out var ratingTopEl))
                    rating = ratingTopEl.GetDouble();
                else if (reviews.Count > 0)
                    rating = reviews.Average(x => x.Rating);

                string availability = stock > 0 ? "In Stock" : "Out of stock";
                if (node.TryGetProperty("availabilityStatus", out var availEl))
                    availability = availEl.GetString() ?? availability;

                db.Products.Add(new Product
                {
                    Id                   = id,
                    Title                = title,
                    Description          = description,
                    Category             = category,
                    Price                = price,
                    Rating               = rating,
                    DiscountPercentage   = discount,
                    Stock                = stock,
                    Brand                = brand,
                    Sku                  = sku,
                    Thumbnail            = thumbnail,
                    Images               = images,
                    AvailabilityStatus   = availability,
                    WarrantyInformation  = node.TryGetProperty("warrantyInformation", out var warrantyEl) ? warrantyEl.GetString() : null,
                    ShippingInformation  = node.TryGetProperty("shippingInformation", out var shippingEl) ? shippingEl.GetString() : null,
                    ReturnPolicy         = node.TryGetProperty("returnPolicy", out var retEl) ? retEl.GetString() : null,
                    MinimumOrderQuantity = node.TryGetProperty("minimumOrderQuantity", out var moqEl) ? moqEl.GetInt32() : (int?)null,
                    Reviews              = reviews,
                    Dimensions           = dims,
                    RawJson              = node.ToString() ?? ""
                });
            }
            catch { /* skip bad rows */ }
        }

        await db.SaveChangesAsync();
    }
}
