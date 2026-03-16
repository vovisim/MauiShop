using MauiShop.Models;

namespace MauiShop.Services;

public interface ICartService
{
    List<CartItem> Items { get; }
    int TotalCount { get; }
    decimal TotalAmount { get; }

    void AddProduct(Product product);
    void RemoveProduct(int productId);
    void UpdateQuantity(int productId, int quantity);
    void Clear();

    event EventHandler CartChanged;
}

public class CartService : ICartService
{
    private readonly List<CartItem> _items = [];

    public List<CartItem> Items => _items;
    public int TotalCount => _items.Sum(i => i.Quantity);
    public decimal TotalAmount => _items.Sum(i => i.TotalPrice);

    public event EventHandler CartChanged = null!;

    public void AddProduct(Product product)
    {
        var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);
        if (existing is not null)
            existing.Quantity++;
        else
            _items.Add(new CartItem { Product = product, Quantity = 1 });

        CartChanged?.Invoke(this, EventArgs.Empty);
    }

    public void RemoveProduct(int productId)
    {
        var item = _items.FirstOrDefault(i => i.Product.Id == productId);
        if (item is not null)
        {
            _items.Remove(item);
            CartChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        var item = _items.FirstOrDefault(i => i.Product.Id == productId);
        if (item is null) return;

        if (quantity <= 0)
            _items.Remove(item);
        else
            item.Quantity = quantity;

        CartChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Clear()
    {
        _items.Clear();
        CartChanged?.Invoke(this, EventArgs.Empty);
    }
}
