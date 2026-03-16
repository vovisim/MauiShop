using MauiShop.ViewModels;

namespace MauiShop.Views;

public partial class NumberReversePage : ContentPage
{
    public NumberReversePage(NumberReverseViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
