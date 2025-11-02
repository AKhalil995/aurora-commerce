namespace ShopApi.Data;

public record DimensionsDto(double Width, double Height, double Depth);

public record ProductDto(
    string Title,
    decimal Price,
    int Stock,
    double Rating = 0,
    double? DiscountPercentage = null,
    string? Description = null,
    string? Category = null,
    string? Brand = null,
    string? Sku = null,
    string? WarrantyInformation = null,
    string? ShippingInformation = null,
    string? ReturnPolicy = null,
    int? MinimumOrderQuantity = null,
    string? Thumbnail = null,
    List<string>? Images = null,
    List<Review>? Reviews = null,
    string? AvailabilityStatus = null,
    string? RawJson = null,
    DimensionsDto? Dimensions = null
);

public record ProductListItemDto(
    int Id,
    string Title,
    string? Category,
    string? Brand,
    decimal Price,
    double Rating,
    double? DiscountPercentage,
    int Stock,
    string? Thumbnail
);

public record ProductDetailDto(
    int Id,
    string Title,
    string Description,
    string? Category,
    string? Brand,
    string? Sku,
    decimal Price,
    double Rating,
    double? DiscountPercentage,
    int Stock,
    string? AvailabilityStatus,
    string? WarrantyInformation,
    string? ShippingInformation,
    string? ReturnPolicy,
    int? MinimumOrderQuantity,
    DimensionsDto? Dimensions,
    IReadOnlyList<string> Images,
    IReadOnlyList<Review> Reviews
);

public record ProductMetaDto(
    IReadOnlyList<string> Categories,
    IReadOnlyList<string> Brands,
    decimal MinPrice,
    decimal MaxPrice,
    double MinRating,
    double MaxRating
);

public record AddItemDto(int ProductId, int Quantity);
public record AmountDto(int Amount);

// NEW: update-qty DTO for cart PATCH
public record UpdateQtyDto(int Quantity);

public record CartLineDto(int ProductId, string Title, int Quantity,
                          decimal UnitPrice, decimal LineTotal, string Thumbnail);

public record CartDto(int Id, List<CartLineDto> Items, decimal Subtotal)
{
    public CartDto(Cart c) : this(
        c.Id,
        c.Items.Select(i => new CartLineDto(
            i.ProductId,
            i.Product?.Title ?? "",
            i.Quantity,
            i.UnitPrice,
            i.UnitPrice * i.Quantity,
            i.Product?.Thumbnail ?? ""
        )).ToList(),
        c.Items.Sum(i => i.UnitPrice * i.Quantity))
    { }
}

// NEW: Query + paging for products
public record ProductQuery(
    string? Search,
    string? Category,
    string? Brand,
    decimal? MinPrice,
    decimal? MaxPrice,
    double? MinRating,
    string? Sort,
    int Page = 1,
    int PageSize = 24
);

public record Paged<T>(IEnumerable<T> Items, int Total, int Page, int PageSize)
{
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(Total / (double)Math.Max(1, PageSize)));
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}
