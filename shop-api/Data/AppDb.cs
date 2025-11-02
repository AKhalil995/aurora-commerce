using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ShopApi.Data;

public class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();

    // ---- Helper lives OUTSIDE OnModelCreating (OK for expression trees) ----
    private static List<T> ReadList<T>(string v)
    {
        if (string.IsNullOrWhiteSpace(v)) return new();
        try { return JsonSerializer.Deserialize<List<T>>(v, (JsonSerializerOptions?)null) ?? new(); }
        catch { return new(); }
    }

    protected override void OnModelCreating(ModelBuilder b)
    {
        // ---------- Value comparers ----------
        var stringListComparer = new ValueComparer<List<string>>(
            (x, y) => x == y || (x != null && y != null && x.SequenceEqual(y)),
            x => x == null ? 0 : x.Aggregate(0, (acc, v) => HashCode.Combine(acc, v == null ? 0 : v.GetHashCode())),
            x => x == null ? new List<string>() : x.ToList()
        );

        var reviewListComparer = new ValueComparer<List<Review>>(
            (x, y) =>
                x == y ||
                (x != null && y != null &&
                 x.Count == y.Count &&
                 x.Zip(y).All(p =>
                     p.First.Rating == p.Second.Rating &&
                     (p.First.Comment ?? "") == (p.Second.Comment ?? "") &&
                     (p.First.Date ?? "") == (p.Second.Date ?? "") &&
                     (p.First.ReviewerName ?? "") == (p.Second.ReviewerName ?? "") &&
                     (p.First.ReviewerEmail ?? "") == (p.Second.ReviewerEmail ?? ""))),
            x => x == null
                ? 0
                : x.Aggregate(0, (acc, v) => HashCode.Combine(
                    acc,
                    v.Rating.GetHashCode(),
                    (v.Comment ?? "").GetHashCode(),
                    (v.Date ?? "").GetHashCode(),
                    (v.ReviewerName ?? "").GetHashCode(),
                    (v.ReviewerEmail ?? "").GetHashCode())),
            x => x == null
                ? new List<Review>()
                : x.Select(r => new Review
                {
                    Rating = r.Rating,
                    Comment = r.Comment,
                    Date = r.Date,
                    ReviewerName = r.ReviewerName,
                    ReviewerEmail = r.ReviewerEmail
                }).ToList()
        );

        // ---------- Value converters (referencing STATIC helper, not local function) ----------
        var stringListConverter = new ValueConverter<List<string>, string>(
            v => JsonSerializer.Serialize(v ?? new(), (JsonSerializerOptions?)null),
            v => ReadList<string>(v)
        );

        var reviewListConverter = new ValueConverter<List<Review>, string>(
            v => JsonSerializer.Serialize(v ?? new(), (JsonSerializerOptions?)null),
            v => ReadList<Review>(v)
        );

        // Images <-> TEXT(JSON)
        b.Entity<Product>()
            .Property(p => p.Images)
            .HasConversion(stringListConverter)
            .Metadata.SetValueComparer(stringListComparer);

        // Reviews <-> TEXT(JSON)  (tolerant of null/empty/invalid JSON)
        b.Entity<Product>()
            .Property(p => p.Reviews)
            .HasConversion(reviewListConverter)
            .Metadata.SetValueComparer(reviewListComparer);

        // Owned Dimensions
        b.Entity<Product>().OwnsOne(p => p.Dimensions);

        // Money precision
        b.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
        b.Entity<CartItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);
    }
}
