using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiShop.Models;
using MauiShop.Services;

namespace MauiShop.ViewModels;

[QueryProperty(nameof(ProductId), "ProductId")]
public partial class ProductDetailViewModel : BaseViewModel
{
    private readonly IProductService _productService;
    private readonly ICartService _cartService;

    [ObservableProperty]
    private int _productId;

    [ObservableProperty]
    private Product? _product;

    [ObservableProperty]
    private bool _isAddedToCart;

    public ProductDetailViewModel(IProductService productService, ICartService cartService)
    {
        _productService = productService;
        _cartService = cartService;
        Title = "Товар";
    }

    partial void OnProductIdChanged(int value) => LoadProductCommand.Execute(null);

    [RelayCommand]
    private async Task LoadProductAsync()
    {
        if (IsBusy || ProductId <= 0) return;
        IsBusy = true;

        try
        {
            Product = await _productService.GetProductByIdAsync(ProductId);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddToCartAsync()
    {
        if (Product is null) return;

        _cartService.AddProduct(Product);
        IsAddedToCart = true;

        await Task.Delay(2000);
        IsAddedToCart = false;
    }

    [RelayCommand]
    private void ToggleFavorite()
    {
        if (Product is null) return;
        Product.IsFavorite = !Product.IsFavorite;
        OnPropertyChanged(nameof(Product));
    }

    [RelayCommand]
    private async Task GoBackAsync() =>
        await Shell.Current.GoToAsync("..");
}
