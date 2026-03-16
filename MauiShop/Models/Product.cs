namespace MauiShop.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public bool IsAvailable { get; set; } = true;
    public bool IsFavorite { get; set; }
    public Category? Category { get; set; }
    public List<string> Tags { get; set; } = [];

    public bool HasDiscount => OldPrice.HasValue && OldPrice.Value > Price;

    public int DiscountPercent =>
        HasDiscount ? (int)Math.Round((1 - Price / OldPrice!.Value) * 100) : 0;

    public string PriceFormatted => $"{Price:N0} ₽";
    public string OldPriceFormatted => OldPrice.HasValue ? $"{OldPrice.Value:N0} ₽" : string.Empty;
    public string RatingFormatted => $"{Rating:F1}";
}
