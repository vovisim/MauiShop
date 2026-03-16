namespace MauiShop.Models;

public class CartItem
{
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; } = 1;

    public decimal TotalPrice => Product.Price * Quantity;
    public string TotalPriceFormatted => $"{TotalPrice:N0} ₽";
}

public class Order
{
    public int Id { get; set; }
    public List<CartItem> Items { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public string DeliveryAddress { get; set; } = string.Empty;

    public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
    public string TotalAmountFormatted => $"{TotalAmount:N0} ₽";
    public int TotalItemsCount => Items.Sum(i => i.Quantity);
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public List<Order> Orders { get; set; } = [];
    public List<Product> Favorites { get; set; } = [];
}
