using Lab_10.Data;

namespace Lab_10;

public partial class MainPage : ContentPage
{
    private bool _autoLoginChecked;

    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Automatic login when credentials were saved in Preferences
        if (!_autoLoginChecked && Preferences.ContainsKey("Name"))
        {
            _autoLoginChecked = true;
            await Navigation.PushAsync(new Page1());
        }
    }

    private async void Button_Clicked(object? sender, EventArgs e)
    {
        var username = txt1.Text?.Trim() ?? string.Empty;
        var password = txt2.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlertAsync("Alert", "Please enter username and password", "OK");
            return;
        }

        var (isValid, errorMessage) = await DatabaseHelper.ValidateUserAsync(username, password);
        if (!string.IsNullOrEmpty(errorMessage))
        {
            await DisplayAlertAsync("Database Error", errorMessage, "OK");
            return;
        }

        if (isValid)
        {
            Preferences.Set("Name", username);
            Preferences.Set("Pass", password);
            _autoLoginChecked = true;
            await Navigation.PushAsync(new Page1());
        }
        else
        {
            await DisplayAlertAsync("Alert", "Wrong username or password", "OK");
        }
    }

    private async void Register_Clicked(object? sender, EventArgs e)
    {
        var username = txt1.Text?.Trim() ?? string.Empty;
        var password = txt2.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlertAsync("Alert", "Please enter username and password to register", "OK");
            return;
        }

        var (success, message) = await DatabaseHelper.RegisterUserAsync(username, password);
        if (success)
        {
            Preferences.Set("Name", username);
            Preferences.Set("Pass", password);
            _autoLoginChecked = true;
            await DisplayAlertAsync("Success", message, "OK");
            await Navigation.PushAsync(new Page1());
        }
        else
        {
            await DisplayAlertAsync("Alert", message, "OK");
        }
    }
}
