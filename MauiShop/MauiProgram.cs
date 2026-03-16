using Microsoft.Extensions.Logging;
using MauiShop.Views;
using MauiShop.ViewModels;
using MauiShop.Services;

namespace MauiShop;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<IProductService, ProductService>();
        builder.Services.AddSingleton<ICartService, CartService>();

        builder.Services.AddTransient<NumberReversePage>();
        builder.Services.AddTransient<NumberReverseViewModel>();

        builder.Services.AddTransient<CatalogPage>();
        builder.Services.AddTransient<CatalogViewModel>();

        builder.Services.AddTransient<ProductDetailPage>();
        builder.Services.AddTransient<ProductDetailViewModel>();

        builder.Services.AddTransient<CartPage>();
        builder.Services.AddTransient<CartViewModel>();

        builder.Services.AddTransient<ProfilePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
