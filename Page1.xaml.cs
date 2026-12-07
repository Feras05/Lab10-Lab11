using Lab_10.Data;
using Lab_10.Models;

namespace Lab_10;

public partial class Page1 : ContentPage
{
    private readonly List<BookCata> BookC = new()
    {
        new BookCata { cataTitle = "Science Books", ImageUrl = "cat_science.png", cata = 1 },
        new BookCata { cataTitle = "Programming Books", ImageUrl = "cat_programming.png", cata = 2 },
        new BookCata { cataTitle = "Math Books", ImageUrl = "cat_math.png", cata = 3 },
        new BookCata { cataTitle = "IT Books", ImageUrl = "cat_it.png", cata = 4 },
        new BookCata { cataTitle = "General Books", ImageUrl = "cat_general.png", cata = 5 },
        new BookCata { cataTitle = "Data Books", ImageUrl = "cat_data.png", cata = 6 }
    };

    public Page1()
    {
        InitializeComponent();
        collView.ItemsSource = BookC;
        collView.SelectedItem = BookC[0];
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateCartBadge();
    }

    private void UpdateCartBadge()
    {
        int count = Page2.GetCartItemCount();
        tbCart.Text = $"Cart ({count})";
        lblCartStatus.Text = count > 0 ? $"Cart: {count} book(s) selected" : "Cart is empty";
    }

    private async void OnCollectionViewSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not BookCata current)
        {
            return;
        }

        var (books, errorMessage) = await DatabaseHelper.GetBooksByCategoryAsync(current.cata);
        if (!string.IsNullOrEmpty(errorMessage))
        {
            await DisplayAlert("Database Error", errorMessage, "OK");
            return;
        }

        myListView.ItemsSource = books;
    }

    private async void OnAddToCartClicked(object? sender, EventArgs e)
    {
        Book? bookToAdd = null;

        if (sender is Button btn && btn.CommandParameter is Book b1)
        {
            bookToAdd = b1;
        }
        else if (sender is ImageButton imgBtn && imgBtn.CommandParameter is Book b2)
        {
            bookToAdd = b2;
        }

        if (bookToAdd is null)
        {
            return;
        }

        Page2.AddBookToCart(bookToAdd);
        UpdateCartBadge();

        await DisplayAlert("Cart Updated", $"Added '{bookToAdd.Title}' to cart! You can add more books or tap 'View Cart' to buy.", "OK");
    }

    private async void OnViewCartClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new Page2());
    }

    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        Page2.ClearCart();
        Preferences.Remove("Pass");
        Preferences.Remove("Name");
        await Navigation.PopToRootAsync();
    }
}
