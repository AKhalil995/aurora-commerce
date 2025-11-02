using System.Text.Json;

namespace ShopApi.Data;

public class Review
{
    public double Rating { get; set; }
    public string Comment { get; set; } = "";
    public string Date { get; set; } = "";
    public string ReviewerName { get; set; } = "";
    public string ReviewerEmail { get; set; } = "";
}

public class Dimensions
{
    public double Width { get; set; }
    public double Height { get; set; }
    public double Depth { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public double Rating { get; set; }
    public double? DiscountPercentage { get; set; }
    public int Stock { get; set; }
    public string Brand { get; set; } = "";
    public string Sku { get; set; } = "";
    public string Thumbnail { get; set; } = "";
    public List<string> Images { get; set; } = new();
    public string AvailabilityStatus { get; set; } = "In Stock";
    public Dimensions? Dimensions { get; set; }
    public string? WarrantyInformation { get; set; }
    public string? ShippingInformation { get; set; }
    public string? ReturnPolicy { get; set; }
    public int? MinimumOrderQuantity { get; set; }
    public List<Review> Reviews { get; set; } = new();
    public string RawJson { get; set; } = "";
}

public class Cart
{
    public int Id { get; set; }
    public List<CartItem> Items { get; set; } = new();
}

public class CartItem
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
