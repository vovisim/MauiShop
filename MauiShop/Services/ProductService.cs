using MauiShop.Models;

namespace MauiShop.Services;

public interface IProductService
{
    Task<List<Product>> GetProductsAsync(string? searchQuery = null, int? categoryId = null);
    Task<Product?> GetProductByIdAsync(int id);
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Product>> GetFeaturedProductsAsync();
}

public class ProductService : IProductService
{
    private readonly List<Category> _categories =
    [
        new() { Id = 1, Name = "Электроника", Icon = "🔌" },
        new() { Id = 2, Name = "Одежда",      Icon = "👕" },
        new() { Id = 3, Name = "Книги",        Icon = "📚" },
        new() { Id = 4, Name = "Спорт",        Icon = "⚽" },
        new() { Id = 5, Name = "Дом",          Icon = "🏠" },
    ];

    private readonly List<Product> _products;

    public ProductService()
    {
        _products =
        [
            new()
            {
                Id = 1, Name = "iPhone 15 Pro", Brand = "Apple",
                Description = "Новейший флагман Apple с чипом A17 Pro, титановым корпусом и улучшенной системой камер.",
                Price = 89990, OldPrice = 99990,
                ImageUrl = "https://via.placeholder.com/400x400/6C63FF/ffffff?text=iPhone",
                Rating = 4.8, ReviewCount = 1247, Category = _categories[0],
                Tags = ["смартфон", "apple", "флагман"]
            },
            new()
            {
                Id = 2, Name = "MacBook Air M3", Brand = "Apple",
                Description = "Ультратонкий ноутбук с чипом M3, 18 часами автономной работы и великолепным дисплеем Retina.",
                Price = 129990,
                ImageUrl = "https://via.placeholder.com/400x400/43D9AD/ffffff?text=MacBook",
                Rating = 4.9, ReviewCount = 834, Category = _categories[0],
                Tags = ["ноутбук", "apple", "m3"]
            },
            new()
            {
                Id = 3, Name = "Sony WH-1000XM5", Brand = "Sony",
                Description = "Беспроводные наушники с лучшим в классе шумоподавлением и 30 часами воспроизведения.",
                Price = 29990, OldPrice = 39990,
                ImageUrl = "https://via.placeholder.com/400x400/FF6584/ffffff?text=Sony",
                Rating = 4.7, ReviewCount = 562, Category = _categories[0],
                Tags = ["наушники", "sony", "bluetooth"]
            },
            new()
            {
                Id = 4, Name = "Nike Air Max 270", Brand = "Nike",
                Description = "Культовые кроссовки с максимальной воздушной подошвой для непревзойдённого комфорта.",
                Price = 9990, OldPrice = 12990,
                ImageUrl = "https://via.placeholder.com/400x400/1A1B2E/ffffff?text=Nike",
                Rating = 4.5, ReviewCount = 2341, Category = _categories[1],
                Tags = ["кроссовки", "nike", "спорт"]
            },
            new()
            {
                Id = 5, Name = "Мастер и Маргарита", Brand = "АСТ",
                Description = "Бессмертный роман Михаила Булгакова — одно из величайших произведений русской литературы.",
                Price = 590, OldPrice = 790,
                ImageUrl = "https://via.placeholder.com/400x400/9CA3AF/ffffff?text=Book",
                Rating = 4.9, ReviewCount = 5680, Category = _categories[2],
                Tags = ["классика", "роман", "булгаков"]
            },
            new()
            {
                Id = 6, Name = "Samsung Galaxy S24", Brand = "Samsung",
                Description = "Флагман Samsung с функциями Galaxy AI, мощным процессором Snapdragon 8 Gen 3 и отличной камерой.",
                Price = 79990, OldPrice = 89990,
                ImageUrl = "https://via.placeholder.com/400x400/6C63FF/ffffff?text=Samsung",
                Rating = 4.6, ReviewCount = 923, Category = _categories[0],
                Tags = ["смартфон", "samsung", "android"]
            },
        ];
    }

    public Task<List<Product>> GetProductsAsync(string? searchQuery = null, int? categoryId = null)
    {
        var result = _products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(searchQuery))
            result = result.Where(p =>
                p.Name.Contains(searchQuery, StringComparison.OrdinalIgnoreCase) ||
                p.Brand.Contains(searchQuery, StringComparison.OrdinalIgnoreCase));

        if (categoryId.HasValue)
            result = result.Where(p => p.Category?.Id == categoryId.Value);

        return Task.FromResult(result.ToList());
    }

    public Task<Product?> GetProductByIdAsync(int id) =>
        Task.FromResult(_products.FirstOrDefault(p => p.Id == id));

    public Task<List<Category>> GetCategoriesAsync() =>
        Task.FromResult(_categories);

    public Task<List<Product>> GetFeaturedProductsAsync() =>
        Task.FromResult(_products.Where(p => p.Rating >= 4.7).ToList());
}
