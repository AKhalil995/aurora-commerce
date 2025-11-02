using Microsoft.EntityFrameworkCore;
using ShopApi.Data;

namespace ShopApi.Endpoints;

public static class CartEndpoints
{
    public static RouteGroupBuilder MapCart(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/cart");

        g.MapGet("", async (AppDb db) =>
        {
            var cart = await db.Carts.Include(c => c.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync()
                       ?? new Cart();
            return Results.Ok(new CartDto(cart));
        });

        g.MapPost("items", async (AddItemDto req, AppDb db) =>
        {
            if (req.Quantity <= 0) return Results.BadRequest("quantity must be > 0");

            var product = await db.Products.FindAsync(req.ProductId);
            if (product is null) return Results.NotFound("product not found");
            if (product.Stock < req.Quantity) return Results.BadRequest("out of stock");

            var cart = await db.Carts.Include(c => c.Items).FirstOrDefaultAsync();
            if (cart is null) { cart = new Cart(); db.Carts.Add(cart); }

            var line = cart.Items.FirstOrDefault(i => i.ProductId == req.ProductId);
            if (line is null)
                cart.Items.Add(new CartItem { ProductId = product.Id, Quantity = req.Quantity, UnitPrice = product.Price });
            else
                line.Quantity += req.Quantity;

            product.Stock -= req.Quantity;
            product.AvailabilityStatus = product.Stock > 0 ? "In Stock" : "Out of stock";

            await db.SaveChangesAsync();
            return Results.Ok(new CartDto(cart));
        });

        // NEW: change quantity (0 removes)
        g.MapPatch("items/{productId:int}", async (int productId, UpdateQtyDto body, AppDb db) =>
        {
            var cart = await db.Carts.Include(c => c.Items).FirstOrDefaultAsync();
            if (cart is null) return Results.NotFound();

            var line = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (line is null) return Results.NotFound();

            var product = await db.Products.FindAsync(productId);
            if (product is null) return Results.NotFound("product not found");

            var newQty = Math.Max(0, body.Quantity);
            var delta = newQty - line.Quantity;

            if (delta > 0 && product.Stock < delta) return Results.BadRequest("out of stock");

            // adjust stock opposite of delta
            product.Stock -= delta;
            product.AvailabilityStatus = product.Stock > 0 ? "In Stock" : "Out of stock";

            if (newQty == 0)
                cart.Items.Remove(line);
            else
                line.Quantity = newQty;

            await db.SaveChangesAsync();
            return Results.Ok(new CartDto(cart));
        });

        g.MapDelete("items/{productId:int}", async (int productId, AppDb db) =>
        {
            var cart = await db.Carts.Include(c => c.Items).FirstOrDefaultAsync();
            if (cart is null) return Results.NotFound();

            var line = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (line is null) return Results.NotFound();

            var p = await db.Products.FindAsync(productId);
            if (p is not null) { p.Stock += line.Quantity; p.AvailabilityStatus = p.Stock > 0 ? "In Stock" : "Out of stock"; }

            cart.Items.Remove(line);
            await db.SaveChangesAsync();
            return Results.Ok(new CartDto(cart));
        });

        g.MapPost("clear", async (AppDb db) =>
        {
            var cart = await db.Carts.Include(c => c.Items).FirstOrDefaultAsync();
            if (cart is null) return Results.Ok(new CartDto(new Cart()));

            foreach (var i in cart.Items)
                if (await db.Products.FindAsync(i.ProductId) is { } p)
                { p.Stock += i.Quantity; p.AvailabilityStatus = p.Stock > 0 ? "In Stock" : "Out of stock"; }

            cart.Items.Clear();
            await db.SaveChangesAsync();
            return Results.Ok(new CartDto(cart));
        });

        return g;
    }
}
