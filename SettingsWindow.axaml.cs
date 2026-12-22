using Avalonia.Controls;
using Avalonia.Interactivity;

namespace uchpr;

public partial class SettingsWindow : Window
{
    private int _selectedWidth = 750;

    public string SelectedColor { get; private set; } = "#A0D6B4";

    public SettingsWindow() : this(750, "#A0D6B4")
    {
    }

    public SettingsWindow(int currentWidth, string currentColor)
    {
        InitializeComponent();

        _selectedWidth = currentWidth;
        SelectedColor = currentColor;

        Width650.IsChecked = currentWidth == 650;
        Width750.IsChecked = currentWidth == 750;
        Width850.IsChecked = currentWidth == 850;
        Width950.IsChecked = currentWidth == 950;
        Width1050.IsChecked = currentWidth == 1050;
        Width1150.IsChecked = currentWidth == 1150;
        Width1250.IsChecked = currentWidth == 1250;

        ColorMint.IsChecked = currentColor == "#A0D6B4";
        ColorBlue.IsChecked = currentColor == "#A8C7FA";
        ColorLilac.IsChecked = currentColor == "#C8B6E2";
        ColorPeach.IsChecked = currentColor == "#F4C7AB";
        ColorGray.IsChecked = currentColor == "#B8C0CC";
        ColorDarkBlue.IsChecked = currentColor == "#263445";
    }

    private void WidthOption_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not CheckBox selected || selected.IsChecked != true)
            return;

        Width650.IsChecked = selected == Width650;
        Width750.IsChecked = selected == Width750;
        Width850.IsChecked = selected == Width850;
        Width950.IsChecked = selected == Width950;
        Width1050.IsChecked = selected == Width1050;
        Width1150.IsChecked = selected == Width1150;
        Width1250.IsChecked = selected == Width1250;

        if (selected == Width650) _selectedWidth = 650;
        if (selected == Width750) _selectedWidth = 750;
        if (selected == Width850) _selectedWidth = 850;
        if (selected == Width950) _selectedWidth = 950;
        if (selected == Width1050) _selectedWidth = 1050;
        if (selected == Width1150) _selectedWidth = 1150;
        if (selected == Width1250) _selectedWidth = 1250;
    }

    private void ColorOption_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not CheckBox selected || selected.IsChecked != true)
            return;

        ColorMint.IsChecked = selected == ColorMint;
        ColorBlue.IsChecked = selected == ColorBlue;
        ColorLilac.IsChecked = selected == ColorLilac;
        ColorPeach.IsChecked = selected == ColorPeach;
        ColorGray.IsChecked = selected == ColorGray;
        ColorDarkBlue.IsChecked = selected == ColorDarkBlue;

        if (selected == ColorMint) SelectedColor = "#A0D6B4";
        if (selected == ColorBlue) SelectedColor = "#A8C7FA";
        if (selected == ColorLilac) SelectedColor = "#C8B6E2";
        if (selected == ColorPeach) SelectedColor = "#F4C7AB";
        if (selected == ColorGray) SelectedColor = "#B8C0CC";
        if (selected == ColorDarkBlue) SelectedColor = "#263445";
    }

    private void ApplyButton_Click(object? sender, RoutedEventArgs e)
    {
        Close(_selectedWidth);
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        Close(0);
    }
}