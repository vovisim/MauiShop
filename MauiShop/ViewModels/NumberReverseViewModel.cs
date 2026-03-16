using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiShop.ViewModels;

public partial class NumberReverseViewModel : BaseViewModel
{
    [ObservableProperty]
    private string _inputNumber = string.Empty;

    [ObservableProperty]
    private string _reversedNumber = string.Empty;

    [ObservableProperty]
    private bool _hasResult;

    [ObservableProperty]
    private bool _isNegative;

    public NumberReverseViewModel()
    {
        Title = "Задание №1";
    }

    [RelayCommand]
    private void Reverse()
    {
        if (string.IsNullOrWhiteSpace(InputNumber))
        {
            ReversedNumber = string.Empty;
            HasResult = false;
            return;
        }

        var input = InputNumber.Trim();
        IsNegative = input.StartsWith('-');
        var digits = IsNegative ? input[1..] : input;

        if (!long.TryParse(digits, out var number))
        {
            ReversedNumber = "Введите корректное число";
            HasResult = false;
            return;
        }

        var reversed = ReverseNumber(number);
        ReversedNumber = (IsNegative ? "-" : "") + reversed.ToString();
        HasResult = true;
    }

    [RelayCommand]
    private void Clear()
    {
        InputNumber = string.Empty;
        ReversedNumber = string.Empty;
        HasResult = false;
    }

    private static long ReverseNumber(long n)
    {
        long result = 0;
        var absolute = Math.Abs(n);

        while (absolute > 0)
        {
            result = result * 10 + absolute % 10;
            absolute /= 10;
        }

        return result;
    }
}
