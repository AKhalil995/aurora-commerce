namespace ShopApi.Data;

public static class ProductMappings
{
    public static Product ToEntity(this ProductDto dto)
    {
        return new Product
        {
            Title = dto.Title?.Trim() ?? string.Empty,
            Description = dto.Description?.Trim() ?? string.Empty,
            Category = dto.Category?.Trim() ?? string.Empty,
            Price = dto.Price,
            Rating = dto.Rating,
            DiscountPercentage = dto.DiscountPercentage,
            Stock = Math.Max(0, dto.Stock),
            Brand = dto.Brand?.Trim() ?? string.Empty,
            Sku = dto.Sku?.Trim() ?? string.Empty,
            Thumbnail = dto.Thumbnail?.Trim() ?? string.Empty,
            Images = dto.Images?.Where(i => !string.IsNullOrWhiteSpace(i)).Select(i => i.Trim()).ToList() ?? new(),
            AvailabilityStatus = dto.AvailabilityStatus ?? (dto.Stock > 0 ? "In Stock" : "Out of stock"),
            WarrantyInformation = dto.WarrantyInformation?.Trim(),
            ShippingInformation = dto.ShippingInformation?.Trim(),
            ReturnPolicy = dto.ReturnPolicy?.Trim(),
            MinimumOrderQuantity = dto.MinimumOrderQuantity,
            Reviews = dto.Reviews?.Select(CloneReview).ToList() ?? new(),
            Dimensions = dto.Dimensions is null ? null : new Dimensions
            {
                Width = dto.Dimensions.Width,
                Height = dto.Dimensions.Height,
                Depth = dto.Dimensions.Depth
            },
            RawJson = dto.RawJson ?? string.Empty
        };
    }

    public static void Apply(this Product entity, ProductDto dto)
    {
        entity.Title = dto.Title?.Trim() ?? entity.Title;
        entity.Description = dto.Description?.Trim() ?? entity.Description;
        entity.Category = dto.Category?.Trim() ?? entity.Category;
        entity.Price = dto.Price;
        entity.Rating = dto.Rating;
        entity.DiscountPercentage = dto.DiscountPercentage;
        entity.Stock = Math.Max(0, dto.Stock);
        entity.Brand = dto.Brand?.Trim() ?? entity.Brand;
        entity.Sku = dto.Sku?.Trim() ?? entity.Sku;
        entity.Thumbnail = dto.Thumbnail?.Trim() ?? entity.Thumbnail;
        entity.Images = dto.Images?.Where(i => !string.IsNullOrWhiteSpace(i)).Select(i => i.Trim()).ToList()
                      ?? entity.Images;
        entity.AvailabilityStatus = dto.AvailabilityStatus ?? (entity.Stock > 0 ? "In Stock" : "Out of stock");
        entity.WarrantyInformation = dto.WarrantyInformation?.Trim() ?? entity.WarrantyInformation;
        entity.ShippingInformation = dto.ShippingInformation?.Trim() ?? entity.ShippingInformation;
        entity.ReturnPolicy = dto.ReturnPolicy?.Trim() ?? entity.ReturnPolicy;
        entity.MinimumOrderQuantity = dto.MinimumOrderQuantity ?? entity.MinimumOrderQuantity;
        entity.Reviews = dto.Reviews?.Select(CloneReview).ToList() ?? entity.Reviews;

        if (dto.Dimensions is not null)
        {
            entity.Dimensions ??= new Dimensions();
            entity.Dimensions.Width = dto.Dimensions.Width;
            entity.Dimensions.Height = dto.Dimensions.Height;
            entity.Dimensions.Depth = dto.Dimensions.Depth;
        }
        else if (entity.Dimensions is not null && dto.Dimensions is null)
        {
            entity.Dimensions = null;
        }

        entity.RawJson = dto.RawJson ?? entity.RawJson;
    }

    public static ProductListItemDto ToListDto(this Product entity) =>
        new(
            entity.Id,
            entity.Title,
            string.IsNullOrWhiteSpace(entity.Category) ? null : entity.Category,
            string.IsNullOrWhiteSpace(entity.Brand) ? null : entity.Brand,
            entity.Price,
            entity.Rating,
            entity.DiscountPercentage,
            entity.Stock,
            string.IsNullOrWhiteSpace(entity.Thumbnail) ? entity.Images.FirstOrDefault() : entity.Thumbnail
        );

    public static ProductDetailDto ToDetailDto(this Product entity) =>
        new(
            entity.Id,
            entity.Title,
            entity.Description,
            string.IsNullOrWhiteSpace(entity.Category) ? null : entity.Category,
            string.IsNullOrWhiteSpace(entity.Brand) ? null : entity.Brand,
            string.IsNullOrWhiteSpace(entity.Sku) ? null : entity.Sku,
            entity.Price,
            entity.Rating,
            entity.DiscountPercentage,
            entity.Stock,
            string.IsNullOrWhiteSpace(entity.AvailabilityStatus) ? null : entity.AvailabilityStatus,
            entity.WarrantyInformation,
            entity.ShippingInformation,
            entity.ReturnPolicy,
            entity.MinimumOrderQuantity,
            entity.Dimensions is null ? null : new DimensionsDto(entity.Dimensions.Width, entity.Dimensions.Height, entity.Dimensions.Depth),
            (entity.Images ?? new List<string>()).ToList(),
            (entity.Reviews ?? new List<Review>()).Select(CloneReview).ToList()
        );

    private static Review CloneReview(Review source) => new()
    {
        Rating = source.Rating,
        Comment = source.Comment ?? string.Empty,
        Date = source.Date ?? string.Empty,
        ReviewerName = source.ReviewerName ?? string.Empty,
        ReviewerEmail = source.ReviewerEmail ?? string.Empty
    };
}
