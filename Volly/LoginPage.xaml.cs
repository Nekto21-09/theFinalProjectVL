
using System.Text.Json;

namespace Volly;

public partial class LoginPage : ContentPage
{
    private bool isPasswordVisible = false;

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnBackTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void OnPasswordToggleClicked(object sender, EventArgs e)
    {
        isPasswordVisible = !isPasswordVisible;

        PasswordEntry.IsPassword = !isPasswordVisible;
        PasswordToggleButton.Text = isPasswordVisible ? "◎" : "◉";
    }

    private async void OnForgotPasswordTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert(
            "Forgot password?",
            "Password recovery will be available soon.",
            "OK");
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text))
        {
            await DisplayAlert("Error", "Please enter your email or username.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Error", "Please enter your password.", "OK");
            return;
        }

        try
        {
            HttpClient httpClient = new HttpClient();

            string str = await httpClient.GetStringAsync(
                $"http://localhost:5264/login?email={Uri.EscapeDataString(EmailEntry.Text)}&password={Uri.EscapeDataString(PasswordEntry.Text)}");

            User user = JsonSerializer.Deserialize<User>(str);
           

            await Shell.Current.GoToAsync("//PlayerHP");
        }
        catch
        {
            await DisplayAlertAsync("Error", "An error occurred while logging in.", "OK");
        }
    }

    private async void x(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("SignupPage");
    }
}
