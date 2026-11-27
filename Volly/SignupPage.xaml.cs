using System.Net.Http.Json;
using System.Text.Json;

namespace Volly;

public partial class SignupPage : ContentPage
{
    private string selectedRole = "Player";
    private bool isPasswordVisible = false;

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

        if (!TermsCheckBox.IsChecked)
        {
            await DisplayAlert("Error", "Please agree to the Terms and Conditions.", "OK");
            return;
        }

        try
        {
            using HttpClient httpClient = new HttpClient();

            var request = new
            {
                Name = name,
                Email = email,
                Password = password,
                Role = selectedRole
            };

            HttpResponseMessage response = await httpClient.PostAsJsonAsync(
                "http://localhost:5264/signup",
                request);

            string result = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                // После успешной регистрации открываем страницу игрока.
                // Когда добавим Coach-страницу, направим тренера туда.
                await Shell.Current.GoToAsync("//PlayerHP");
            }
            else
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
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Connection Error", ex.Message, "OK");
        }
    }

    private async void OnLoginTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("LoginPage");
    }

    private class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
    }
}