using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Cronycal.Data.Services;

namespace Cronycal;

public partial class MainWindow : Window
{
    private readonly IBooksService booksService;

    public MainWindow(IBooksService booksServices)
    {
        this.booksService = booksServices;
        InitializeComponent();
    }

    private void OnTitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private async void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        var books = await this.booksService.GetBooks();

        Close();
    }
}
