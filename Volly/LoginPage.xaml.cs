using System.Net.Http.Json;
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
        string email = EmailEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(email))
        {
            await DisplayAlert("Error", "Please enter your email.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Error", "Please enter your password.", "OK");
            return;
        }

        try
        {
            using HttpClient httpClient = new HttpClient();

            var request = new
            {
                Email = email,
                Password = password
            };

            HttpResponseMessage response = await httpClient.PostAsJsonAsync(
                "http://localhost:5264/login",
                request);

            string result = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                await Shell.Current.GoToAsync("//PlayerHP");
            }
            else
            {
                ApiResponse? error =
                    JsonSerializer.Deserialize<ApiResponse>(result);

                await DisplayAlert(
                    "Login Error",
                    error?.Message ?? result,
                    "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Connection Error", ex.Message, "OK");
        }
    }

    private async void x(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("SignupPage");
    }

    private class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
    }
}