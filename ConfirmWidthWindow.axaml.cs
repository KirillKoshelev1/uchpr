using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;

namespace uchpr;


public partial class ConfirmWidthWindow : Window
{
    public ConfirmWidthWindow(int width)
    {
        InitializeComponent();

        MessageText.Text =
            $"Вы действительно хотите изменить ширину окна на {width} пикселей?";
    }
    public ConfirmWidthWindow() : this(750)
    {
    }
    private void OkButton_Click(object? sender, RoutedEventArgs e)
    {
        Close(true);
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }
}
