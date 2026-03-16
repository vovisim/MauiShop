using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiShop.Models;
using MauiShop.Services;
using System.Collections.ObjectModel;

namespace MauiShop.ViewModels;

public partial class CartViewModel : BaseViewModel
{
    private readonly ICartService _cartService;

    [ObservableProperty]
    private ObservableCollection<CartItem> _items = [];

    [ObservableProperty]
    private string _totalAmount = "0 ₽";

    [ObservableProperty]
    private bool _isEmpty = true;

    public CartViewModel(ICartService cartService)
    {
        _cartService = cartService;
        Title = "Корзина";

        _cartService.CartChanged += (_, _) => Refresh();
        Refresh();
    }

    private void Refresh()
    {
        Items = new ObservableCollection<CartItem>(_cartService.Items);
        TotalAmount = $"{_cartService.TotalAmount:N0} ₽";
        IsEmpty = Items.Count == 0;
    }

    [RelayCommand]
    private void Increment(CartItem item) =>
        _cartService.UpdateQuantity(item.Product.Id, item.Quantity + 1);

    [RelayCommand]
    private void Decrement(CartItem item) =>
        _cartService.UpdateQuantity(item.Product.Id, item.Quantity - 1);

    [RelayCommand]
    private void Remove(CartItem item) =>
        _cartService.RemoveProduct(item.Product.Id);

    [RelayCommand]
    private async Task CheckoutAsync()
    {
        if (IsEmpty) return;
        await Shell.Current.DisplayAlert(
            "Оформление заказа",
            $"Ваш заказ на сумму {TotalAmount} принят! Ожидайте доставку.",
            "Отлично!");
        _cartService.Clear();
    }
}
