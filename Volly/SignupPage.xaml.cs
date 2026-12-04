using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Volly;

public partial class SignupPage : ContentPage
{
    private const string ApiBaseUrl = "http://localhost:5264";

    private string selectedRole = "Player";
    private bool isPasswordVisible;

    public SignupPage()
    {
        InitializeComponent();
        UpdateRoleSelection();
    }

    private async void OnBackTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void OnPlayerSelected(object sender, TappedEventArgs e)
    {
        selectedRole = "Player";
        InvitationCodeSection.IsVisible = true;
        UpdateRoleSelection();
    }

    private void OnCoachSelected(object sender, TappedEventArgs e)
    {
        selectedRole = "Coach";
        InvitationCodeSection.IsVisible = false;
        UpdateRoleSelection();
    }

    private void UpdateRoleSelection()
    {
        bool isPlayer = selectedRole == "Player";

        PlayerRoleBorder.Background = new SolidColorBrush(
            isPlayer ? Color.FromArgb("#1B2942") : Colors.Transparent);

        CoachRoleBorder.Background = new SolidColorBrush(
            !isPlayer ? Color.FromArgb("#1B2942") : Colors.Transparent);

        PlayerRoleLabel.TextColor = Colors.White;
        CoachRoleLabel.TextColor = Colors.White;
    }

    private void OnPasswordToggleClicked(object sender, EventArgs e)
    {
        isPasswordVisible = !isPasswordVisible;
        PasswordEntry.IsPassword = !isPasswordVisible;
        PasswordToggleButton.Text = isPasswordVisible ? "◎" : "◉";
    }

    private async void OnCreateAccountClicked(object sender, EventArgs e)
    {
        string name = FullNameEntry.Text?.Trim() ?? "";
        string email = EmailEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";
        string teamCode = InvitationCodeEntry.Text?.Trim().ToUpperInvariant() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Error", "Please enter your full name.", "OK");
            return;
        }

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

        if (selectedRole == "Player" && string.IsNullOrWhiteSpace(teamCode))
        {
            await DisplayAlert(
                "Error",
                "Please enter your team's invitation code.",
                "OK");
            return;
        }

        if (!TermsCheckBox.IsChecked)
        {
            await DisplayAlert(
                "Error",
                "Please agree to the Terms and Conditions.",
                "OK");
            return;
        }

        try
        {
            using HttpClient httpClient = new();

            var request = new SignupRequest
            {
                Name = name,
                Email = email,
                Password = password,
                Role = selectedRole,
                TeamCode = selectedRole == "Player" ? teamCode : null
            };

            HttpResponseMessage response = await httpClient.PostAsJsonAsync(
                $"{ApiBaseUrl}/signup",
                request);

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                ApiResponse? error = JsonSerializer.Deserialize<ApiResponse>(
                    result,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                await DisplayAlert(
                    "Signup Error",
                    error?.Message ?? result,
                    "OK");

                return;
            }

            SignupResponse? signupResponse =
                JsonSerializer.Deserialize<SignupResponse>(
                    result,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            UserInfo? user = signupResponse?.User;

            if (user == null || user.Id <= 0)
            {
                await DisplayAlert(
                    "Signup Error",
                    "The server returned an invalid user account.",
                    "OK");

                return;
            }

            // Save the newly registered account.
            Preferences.Set("CurrentUserId", user.Id);
            Preferences.Set("CurrentUserName", user.Name ?? name);
            Preferences.Set("CurrentUserRole", user.Role ?? selectedRole);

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

            if (selectedRole == "Coach")
            {
                await Shell.Current.GoToAsync("//CoachHP");
            }
            else
            {
                await Shell.Current.GoToAsync("//PlayerHP");
            }
        }
        catch (HttpRequestException)
        {
            await DisplayAlert(
                "Connection Error",
                "Could not connect to the Volly server. Make sure the server is running.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Signup Error", ex.Message, "OK");
        }
    }

    private async void OnLoginTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("LoginPage");
    }

    private class SignupRequest
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "Player";
        public string? TeamCode { get; set; }
    }

    private class SignupResponse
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
        public bool Success { get; set; }
        public string? Message { get; set; }
    }
}