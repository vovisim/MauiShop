using MauiShop.ViewModels;

namespace MauiShop.Views;

public partial class CartPage : ContentPage
{
    public CartPage(CartViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
