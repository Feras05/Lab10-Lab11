using System.Collections.ObjectModel;
using Lab_10.Data;
using Lab_10.Models;

namespace Lab_10;

public partial class Page2 : ContentPage
{
    private static readonly ObservableCollection<Book> BuyBooks = new();

    public Page2(Book? bk = null)
    {
        InitializeComponent();

        if (bk is not null)
        {
            AddBookToCart(bk);
        }

        myListView.ItemsSource = BuyBooks;
        UpdateTotal();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateTotal();
    }

    public static void AddBookToCart(Book bk)
    {
        var existing = BuyBooks.FirstOrDefault(b => b.Title == bk.Title);
        if (existing is null)
        {
            var cartItem = new Book
            {
                Id = bk.Id,
                Title = bk.Title,
                Price = bk.Price,
                ImageUrl = bk.ImageUrl,
                info = bk.info,
                quant = 1,
                BookQuantity = bk.BookQuantity
            };
            BuyBooks.Add(cartItem);
        }
        else
        {
            existing.quant++;
        }
    }

    public static int GetCartItemCount()
    {
        return BuyBooks.Sum(b => b.quant);
    }

    public static void ClearCart() => BuyBooks.Clear();

    private void UpdateTotal()
    {
        int total = BuyBooks.Sum(b => b.quant * b.Price);
        lblTotal.Text = $"{total} SR";
    }

    private void OnDecreaseClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Book book)
        {
            if (book.quant > 1)
            {
                book.quant--;
            }
            else
            {
                BuyBooks.Remove(book);
            }
            UpdateTotal();
        }
    }

    private void OnIncreaseClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Book book)
        {
            book.quant++;
            UpdateTotal();
        }
    }

    private async void Button_Clicked_1(object? sender, EventArgs e)
    {
        var selectedItems = BuyBooks.Where(b => b.quant > 0).ToList();
        if (selectedItems.Count == 0)
        {
            await DisplayAlert("Cart is Empty", "Please select at least one book before clicking buy.", "OK");
            return;
        }

        var custname = Preferences.Get("Name", "Customer");
        var (success, orderId, total, errorMessage) = await DatabaseHelper.CheckoutOrderAsync(custname, selectedItems);

        if (!success)
        {
            await DisplayAlert("Alert", errorMessage ?? "Unable to complete purchase.", "OK");
            return;
        }

        await DisplayAlert(
            "Order Confirmed",
            $"Thank You for your purchase! You need to pay {total} SR (Order #{orderId})",
            "OK");

        BuyBooks.Clear();
        UpdateTotal();
        await Navigation.PopAsync();
    }

    private async void OnBrowseClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void ImageButton_Clicked(object? sender, EventArgs e)
    {
        BuyBooks.Clear();

        if (Preferences.ContainsKey("Name"))
        {
            Preferences.Remove("Pass");
            Preferences.Remove("Name");
        }

        await Navigation.PopToRootAsync();
    }
}
