using MauiShop.ViewModels;

namespace MauiShop.Views;

public partial class CatalogPage : ContentPage
{
    private readonly CatalogViewModel _vm;

    public CatalogPage(CatalogViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadCommand.Execute(null);
    }
}
