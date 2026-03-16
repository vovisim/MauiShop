using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiShop.Models;
using MauiShop.Services;
using System.Collections.ObjectModel;

namespace MauiShop.ViewModels;

public partial class CatalogViewModel : BaseViewModel
{
    private readonly IProductService _productService;
    private readonly ICartService _cartService;

    [ObservableProperty]
    private ObservableCollection<Product> _products = [];

    [ObservableProperty]
    private ObservableCollection<Product> _featuredProducts = [];

    [ObservableProperty]
    private ObservableCollection<Category> _categories = [];

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private Category? _selectedCategory;

    [ObservableProperty]
    private int _cartCount;

    public CatalogViewModel(IProductService productService, ICartService cartService)
    {
        _productService = productService;
        _cartService = cartService;
        Title = "Магазин";

        _cartService.CartChanged += (_, _) => CartCount = _cartService.TotalCount;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            var categories = await _productService.GetCategoriesAsync();
            Categories = new ObservableCollection<Category>(categories);

            var featured = await _productService.GetFeaturedProductsAsync();
            FeaturedProducts = new ObservableCollection<Product>(featured);

            await SearchAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        var products = await _productService.GetProductsAsync(SearchQuery, SelectedCategory?.Id);
        Products = new ObservableCollection<Product>(products);
    }

    [RelayCommand]
    private async Task SelectCategoryAsync(Category? category)
    {
        SelectedCategory = SelectedCategory?.Id == category?.Id ? null : category;
        await SearchAsync();
    }

    [RelayCommand]
    private async Task OpenProductAsync(Product product)
    {
        await Shell.Current.GoToAsync($"///ProductDetailPage?ProductId={product.Id}");
    }

    [RelayCommand]
    private void AddToCart(Product product)
    {
        _cartService.AddProduct(product);
    }
}
