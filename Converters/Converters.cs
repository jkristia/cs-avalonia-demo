using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace Nimbus.Converters;

/// <summary>Two-way equality test for binding a group of RadioButtons to a single value:
/// IsChecked is true when the bound value equals the button's ConverterParameter.</summary>
public sealed class EqualityConverter : IValueConverter
{
    public static readonly EqualityConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Equals(value?.ToString(), parameter?.ToString());

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true && parameter is not null ? parameter : BindingOperations.DoNothing;
}

/// <summary>Turns a "#RRGGBB" hex string into a brush (used for per-page accent colours).</summary>
public sealed class HexBrushConverter : IValueConverter
{
    public static readonly HexBrushConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is string hex && Color.TryParse(hex, out var color)
            ? new SolidColorBrush(color)
            : Brushes.Transparent;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>Maps a "#RRGGBB" hex string to a translucent brush for tinted backgrounds.</summary>
public sealed class HexTintBrushConverter : IValueConverter
{
    public static readonly HexTintBrushConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string hex && Color.TryParse(hex, out var c))
        {
            return new SolidColorBrush(Color.FromArgb(38, c.R, c.G, c.B));
        }
        return Brushes.Transparent;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>True -> green, False -> red. Used for KPI trend text.</summary>
public sealed class TrendBrushConverter : IValueConverter
{
    public static readonly TrendBrushConverter Instance = new();
    private static readonly SolidColorBrush Up = new(Color.Parse("#00B894"));
    private static readonly SolidColorBrush Down = new(Color.Parse("#E17055"));

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? Up : Down;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
