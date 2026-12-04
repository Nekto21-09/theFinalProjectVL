using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Volly;

public partial class LoginPage : ContentPage
{
    private const string ApiBaseUrl = "http://localhost:5264";

    private bool isPasswordVisible;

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
            using HttpClient httpClient = new();

            var request = new LoginRequest
            {
                Email = email,
                Password = password
            };

            HttpResponseMessage response = await httpClient.PostAsJsonAsync(
                $"{ApiBaseUrl}/login",
                request);

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                ApiResponse? error =
                    JsonSerializer.Deserialize<ApiResponse>(result);

                await DisplayAlert(
                    "Login Error",
                    error?.Message ?? "Login failed.",
                    "OK");

                return;
            }

            LoginResponse? loginResponse =
                JsonSerializer.Deserialize<LoginResponse>(result);

            if (loginResponse?.User == null)
            {
                await DisplayAlert(
                    "Login Error",
                    "The server returned an invalid response.",
                    "OK");

                return;
            }

            UserInfo user = loginResponse.User;

            if (user.Id <= 0)
            {
                await DisplayAlert(
                    "Login Error",
                    "The server did not return a valid user ID.",
                    "OK");

                return;
            }

            string name = user.Name ?? "Player";
            string role = user.Role?.Trim() ?? "Player";

            // Save the signed-in account.
            Preferences.Set("CurrentUserName", name);
            Preferences.Set("CurrentUserRole", role);

            // Save IDs as integers.
            // CoachHp reads CurrentUserId as an integer.
            Preferences.Set("CurrentUserId", user.Id);

            if (user.TeamId.HasValue)
            {
                Preferences.Set("CurrentUserTeamId", user.TeamId.Value);
            }
            else
            {
                Preferences.Remove("CurrentUserTeamId");
            }

            if (!string.IsNullOrWhiteSpace(user.TeamCode))
            {
                Preferences.Set("CurrentUserTeamCode", user.TeamCode);
            }
            else
            {
                Preferences.Remove("CurrentUserTeamCode");
            }

            if (role.Equals("Coach", StringComparison.OrdinalIgnoreCase))
            {
                await Shell.Current.GoToAsync("//CoachHP");
            }
            else if (role.Equals("Player", StringComparison.OrdinalIgnoreCase))
            {
                await Shell.Current.GoToAsync("//PlayerHP");
            }
            else
            {
                await DisplayAlert(
                    "Login Error",
                    $"Unknown account role: {role}",
                    "OK");
            }
        }
        catch (HttpRequestException)
        {
            await DisplayAlert(
                "Connection Error",
                "Could not connect to the Volly server. Make sure the server is running and the emulator can reach it.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Login Error",
                ex.Message,
                "OK");
        }
    }

    private async void OnCreateAccountTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("SignupPage");
    }

    private class LoginRequest
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }

    private class LoginResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("user")]
        public UserInfo? User { get; set; }
    }

    private class UserInfo
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("role")]
        public string? Role { get; set; }

        [JsonPropertyName("teamId")]
        public int? TeamId { get; set; }

        [JsonPropertyName("teamCode")]
        public string? TeamCode { get; set; }
    }

    private class ApiResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }
}