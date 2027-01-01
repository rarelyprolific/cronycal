using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform;
using Cronycal.Data.Entities;
using Cronycal.Data.Services;
using Cronycal.UI;

namespace Cronycal;

public partial class MainWindow : Window
{
    private readonly IBooksService? booksService;

    private IBooksService BooksService =>
        booksService
        ?? throw new InvalidOperationException("BooksService is unavailable in design mode.");

    private List<Book> books = [];

    private int? selectedBookId;

    private int currentPage = 1;

    private const int PageSize = 11;

    private bool isBusy;

    // Used by the Avalonia designer
    public MainWindow()
    {
        InitializeComponent();
    }

    // Used by dependency injection
    public MainWindow(IBooksService booksServices)
    {
        this.booksService = booksServices;

        InitializeComponent();

        Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://Cronycal.UI/Assets/books.ico")));

        Opened += OnWindowOpened;
    }

    private async void OnWindowOpened(object? sender, EventArgs e)
    {
        Opened -= OnWindowOpened;

        await LoadBooksAsync();
    }

    // --------------------------------------------------
    // Data loading
    // --------------------------------------------------

    private async Task LoadBooksAsync()
    {
        try
        {
            SetBusy(true);

            books = (await BooksService.GetBooks()).ToList();

            RefreshBookList();
        }
        catch (Exception ex)
        {
            ShowError($"Unable to load books: {ex.Message}");
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void RefreshBookList()
    {
        var search = SearchBox.Text?.Trim() ?? "";

        var filtered = books
            .Where(book =>
                string.IsNullOrEmpty(search)
                || book.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
                || book.Author.Contains(search, StringComparison.OrdinalIgnoreCase)
                || book.ISBN.Contains(search, StringComparison.OrdinalIgnoreCase)
            )
            .OrderBy(book => book.Title)
            .ToList();

        var totalPages = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)PageSize));

        currentPage = Math.Clamp(currentPage, 1, totalPages);

        var page = filtered
            .Skip((currentPage - 1) * PageSize)
            .Take(PageSize)
            .Select(book => new BookListItem(book))
            .ToList();

        BooksGrid.ItemsSource = page;

        var finishedCount = filtered.Count(book => book.FinishedOn.HasValue);

        var readingCount = filtered.Count(book =>
            !book.FinishedOn.HasValue && book.StartedOn.HasValue
        );

        var notStartedCount = filtered.Count(book =>
            !book.FinishedOn.HasValue && !book.StartedOn.HasValue
        );

        BookCountText.Text =
            $"{filtered.Count} books (Reading {readingCount}, Not started {notStartedCount}, Finished {finishedCount})";

        PageText.Text = $"Page {currentPage} of {totalPages}";

        PreviousPageButton.IsEnabled = !isBusy && currentPage > 1;

        NextPageButton.IsEnabled = !isBusy && currentPage < totalPages;
    }

    // --------------------------------------------------
    // Selection
    // --------------------------------------------------

    private void OnBookSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (BooksGrid.SelectedItem is not BookListItem item)
        {
            return;
        }

        var book = books.FirstOrDefault(b => b.Id == item.Id);

        if (book is null)
        {
            return;
        }

        SelectBook(book);
    }

    private void SelectBook(Book book)
    {
        selectedBookId = book.Id;

        EditorHeading.Text = "Edit book";

        TitleBox.Text = book.Title;
        AuthorBox.Text = book.Author;
        ISBNBox.Text = book.ISBN;

        StartedOnPicker.SelectedDate = ToDateTime(book.StartedOn);

        FinishedOnPicker.SelectedDate = ToDateTime(book.FinishedOn);

        DeleteButton.IsEnabled = !isBusy;

        ClearError();
    }

    // --------------------------------------------------
    // Add / update
    // --------------------------------------------------

    private void OnAddBookClick(object? sender, RoutedEventArgs e)
    {
        ClearForm();

        TitleBox.Focus();
    }

    private async void OnSaveBookClick(object? sender, RoutedEventArgs e)
    {
        var title = TitleBox.Text?.Trim() ?? "";
        var author = AuthorBox.Text?.Trim() ?? "";
        var isbn = ISBNBox.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(title))
        {
            ShowError("Please enter a book title.");
            return;
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            ShowError("Please enter an author.");
            return;
        }

        var startedOn = ToDateOnly(StartedOnPicker.SelectedDate);
        var finishedOn = ToDateOnly(FinishedOnPicker.SelectedDate);

        if (startedOn.HasValue && finishedOn.HasValue && finishedOn.Value < startedOn.Value)
        {
            ShowError("The finish date cannot be before the start date.");

            return;
        }

        var book = new Book
        {
            Id = selectedBookId ?? 0,
            Title = title,
            Author = author,
            ISBN = isbn,
            StartedOn = startedOn,
            FinishedOn = finishedOn,
        };

        try
        {
            SetBusy(true);

            if (selectedBookId.HasValue)
            {
                await BooksService.UpdateBook(book);
            }
            else
            {
                await BooksService.AddBook(book);
            }

            ClearForm();

            await LoadBooksAsync();
        }
        catch (Exception ex)
        {
            ShowError($"Unable to save book: {ex.Message}");
        }
        finally
        {
            SetBusy(false);
        }
    }

    // --------------------------------------------------
    // Delete
    // --------------------------------------------------

    private async void OnDeleteBookClick(object? sender, RoutedEventArgs e)
    {
        if (!selectedBookId.HasValue)
        {
            return;
        }

        var book = books.FirstOrDefault(b => b.Id == selectedBookId.Value);

        if (book is null)
        {
            return;
        }

        var confirmed = await ConfirmDeleteAsync(book.Title);

        if (!confirmed)
        {
            return;
        }

        try
        {
            SetBusy(true);

            await BooksService.DeleteBook(book.Id);

            ClearForm();

            await LoadBooksAsync();
        }
        catch (Exception ex)
        {
            ShowError($"Unable to delete book: {ex.Message}");
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task<bool> ConfirmDeleteAsync(string title)
    {
        var dialog = new Window
        {
            Title = "Delete book",
            Width = 400,
            Height = 190,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false,
        };

        var message = new TextBlock
        {
            Text = $"Are you sure you want to delete '{title}'?",
            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
        };

        var cancelButton = new Button { Content = "Cancel", Width = 100 };

        var deleteButton = new Button { Content = "Delete", Width = 100 };

        cancelButton.Click += (_, _) => dialog.Close(false);
        deleteButton.Click += (_, _) => dialog.Close(true);

        var buttons = new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            Spacing = 10,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
        };

        buttons.Children.Add(cancelButton);
        buttons.Children.Add(deleteButton);

        var content = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 25 };

        content.Children.Add(message);
        content.Children.Add(buttons);

        dialog.Content = content;

        return await dialog.ShowDialog<bool>(this);
    }

    // --------------------------------------------------
    // Search and pagination
    // --------------------------------------------------

    private void OnSearchChanged(object? sender, TextChangedEventArgs e)
    {
        currentPage = 1;

        RefreshBookList();
    }

    private void OnPreviousPageClick(object? sender, RoutedEventArgs e)
    {
        if (currentPage <= 1)
        {
            return;
        }

        currentPage--;

        RefreshBookList();
    }

    private void OnNextPageClick(object? sender, RoutedEventArgs e)
    {
        currentPage++;

        RefreshBookList();
    }

    private async void OnRefreshClick(object? sender, RoutedEventArgs e)
    {
        await LoadBooksAsync();
    }

    // --------------------------------------------------
    // Form helpers
    // --------------------------------------------------

    private void OnClearFormClick(object? sender, RoutedEventArgs e)
    {
        ClearForm();
    }

    private void ClearForm()
    {
        selectedBookId = null;

        BooksGrid.SelectedItem = null;

        EditorHeading.Text = "Add a book";

        TitleBox.Text = "";
        AuthorBox.Text = "";
        ISBNBox.Text = "";

        StartedOnPicker.SelectedDate = null;
        FinishedOnPicker.SelectedDate = null;

        DeleteButton.IsEnabled = false;

        ClearError();
    }

    private void OnClearStartedDateClick(object? sender, RoutedEventArgs e)
    {
        StartedOnPicker.SelectedDate = null;
    }

    private void OnClearFinishedDateClick(object? sender, RoutedEventArgs e)
    {
        FinishedOnPicker.SelectedDate = null;
    }

    private static DateOnly? ToDateOnly(DateTime? value)
    {
        return value.HasValue ? DateOnly.FromDateTime(value.Value) : null;
    }

    private static DateTime? ToDateTime(DateOnly? value)
    {
        return value?.ToDateTime(TimeOnly.MinValue);
    }

    // --------------------------------------------------
    // UI state
    // --------------------------------------------------

    private void SetBusy(bool busy)
    {
        isBusy = busy;

        SaveButton.IsEnabled = !busy;

        DeleteButton.IsEnabled = !busy && selectedBookId.HasValue;

        RefreshBookList();
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.IsVisible = true;
    }

    private void ClearError()
    {
        ErrorText.Text = "";
        ErrorText.IsVisible = false;
    }

    // --------------------------------------------------
    // Window controls
    // --------------------------------------------------

    private void OnTitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private async void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
