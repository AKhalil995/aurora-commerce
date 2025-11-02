using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;

namespace ShopApi.Endpoints;

public static class ProductsEndpoints
{
    public static RouteGroupBuilder MapProducts(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/products");

        // LIST with filtering/sorting/pagination
        g.MapGet("", async ([AsParameters] ProductQuery q, AppDb db) =>
        {
            var query = db.Products.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(q.Search))
            {
                var s = q.Search.Trim().ToLower();
                query = query.Where(p =>
                    (p.Title ?? "").ToLower().Contains(s) ||
                    (p.Description ?? "").ToLower().Contains(s) ||
                    (p.Brand ?? "").ToLower().Contains(s) ||
                    (p.Category ?? "").ToLower().Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(q.Category))
                query = query.Where(p => p.Category == q.Category);

            if (!string.IsNullOrWhiteSpace(q.Brand))
                query = query.Where(p => p.Brand == q.Brand);

            if (q.MinPrice is { } min) query = query.Where(p => p.Price >= min);
            if (q.MaxPrice is { } max) query = query.Where(p => p.Price <= max);
            if (q.MinRating is { } mr) query = query.Where(p => p.Rating >= mr);

            // Sorting
            query = (q.Sort?.ToLower() ?? "") switch
            {
                "priceasc"  => query.OrderBy(p => p.Price).ThenBy(p => p.Id),
                "pricedesc" => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
                "ratingdesc"=> query.OrderByDescending(p => p.Rating).ThenBy(p => p.Id),
                "newest"    => query.OrderByDescending(p => p.Id),
                _           => query.OrderBy(p => p.Id)
            };

            var page = Math.Max(1, q.Page);
            var size = Math.Clamp(q.PageSize, 1, 100);

            var total = await query.CountAsync();
            var items = await query
                .Skip((page - 1) * size)
                .Take(size)
                .Select(p => p.ToListDto())
                .ToListAsync();

            return Results.Ok(new Paged<ProductListItemDto>(items, total, page, size));
        });

        // META: categories, brands, price range, etc.
        g.MapGet("meta", async (AppDb db) =>
        {
            var products = db.Products.AsNoTracking();

            var categories = await products
                .Select(p => p.Category)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            var brands = await products
                .Select(p => p.Brand)
                .Where(b => !string.IsNullOrWhiteSpace(b))
                .Distinct()
                .OrderBy(b => b)
                .ToListAsync();

            var hasProducts = await products.AnyAsync();
            decimal minPrice = 0, maxPrice = 0;
            double minRating = 0, maxRating = 0;

            if (hasProducts)
            {
                minPrice = await products.MinAsync(p => p.Price);
                maxPrice = await products.MaxAsync(p => p.Price);
                minRating = await products.MinAsync(p => p.Rating);
                maxRating = await products.MaxAsync(p => p.Rating);
            }

            return Results.Ok(new ProductMetaDto(categories, brands, minPrice, maxPrice, minRating, maxRating));
        });

        // GET by id
        g.MapGet("{id:int}", async (int id, AppDb db) =>
        {
            var p = await db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return p is null ? Results.NotFound() : Results.Ok(p.ToDetailDto());
        });

        // CREATE
        g.MapPost("", async (ProductDto dto, AppDb db) =>
        {
            if (Validate(dto) is { } badRequest) return badRequest;

            var p = dto.ToEntity();
            db.Products.Add(p);
            await db.SaveChangesAsync();
            return Results.Created($"/api/products/{p.Id}", p.ToDetailDto());
        });

        // UPDATE
        g.MapPut("{id:int}", async (int id, ProductDto dto, AppDb db) =>
        {
            if (Validate(dto) is { } badRequest) return badRequest;

            var p = await db.Products.FindAsync(id);
            if (p is null) return Results.NotFound();

            p.Apply(dto);

            await db.SaveChangesAsync();
            return Results.Ok(p.ToDetailDto());
        });

        // DELETE
        g.MapDelete("{id:int}", async (int id, AppDb db) =>
        {
            var p = await db.Products.FindAsync(id);
            if (p is null) return Results.NotFound();
            db.Remove(p);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        // ADD STOCK
        g.MapPost("{id:int}/add-stock", async (int id, AmountDto a, AppDb db) =>
        {
            if (a.Amount <= 0) return Results.BadRequest("amount must be > 0");
            var p = await db.Products.FindAsync(id);
            if (p is null) return Results.NotFound();
            p.Stock += a.Amount;
            p.AvailabilityStatus = p.Stock > 0 ? "In Stock" : "Out of stock";
            await db.SaveChangesAsync();
            return Results.Ok(new { p.Id, p.Stock });
        });

        // NEW: add a review to a product
        g.MapPost("{id:int}/reviews", async (int id, Review review, AppDb db) =>
        {
            if (review is null) return Results.BadRequest("missing review");
            if (review.Rating < 1 || review.Rating > 5) return Results.BadRequest("rating must be 1..5");

            var p = await db.Products.FindAsync(id);
            if (p is null) return Results.NotFound();

            p.Reviews ??= new List<Review>();
            p.Reviews.Add(review);

            // Optional: recompute average rating from reviews
            var avg = p.Reviews.Count == 0 ? 0 : p.Reviews.Average(r => r.Rating);
            p.Rating = Math.Round(avg, 2);

            await db.SaveChangesAsync();
            return Results.Created($"/api/products/{id}/reviews", review);
        });

        return g;
    }

    private static IResult? Validate(ProductDto dto)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(dto.Title))
            errors["title"] = ["Title is required."];

        if (dto.Price < 0)
            errors["price"] = ["Price cannot be negative."];

        if (dto.Stock < 0)
            errors["stock"] = ["Stock cannot be negative."];

        if (dto.DiscountPercentage is < 0 or > 100)
            errors["discountPercentage"] = ["Discount must be between 0 and 100."];

        return errors.Count > 0 ? Results.ValidationProblem(errors) : null;
    }
}
