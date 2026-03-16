using MauiShop.ViewModels;

namespace MauiShop.Views;

public partial class ProductDetailPage : ContentPage
{
    private readonly ProductDetailViewModel _vm;

    public ProductDetailPage(ProductDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_vm.Product is null && _vm.ProductId > 0)
            _vm.LoadProductCommand.Execute(null);
    }
}
