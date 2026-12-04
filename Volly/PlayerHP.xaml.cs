using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Volly;

public partial class PlayerHP : ContentPage
{
    private double? waterConsumed;
    private double? sleepHours;

    private readonly HttpClient httpClient = new();
    private const string ApiBaseUrl = "http://localhost:5264";

    public PlayerHP()
    {
        InitializeComponent();

        PlayerNameLabel.Text = Preferences.Get("CurrentUserName", "Player");

        UpdateGreeting();
        UpdateWater();
        UpdateSleep();
        UpdateWeeklyProgress();
    }

    // ---------------- TEAM ----------------

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadHomeTeamAsync();
    }

    private async Task LoadHomeTeamAsync()
    {
        int teamId = Preferences.Get("CurrentUserTeamId", 0);

        if (teamId <= 0)
        {
            HomeTeamNameLabel.Text = "No team yet";
            HomeTeamInfoLabel.Text = "Join a team to see its details.";
            return;
        }

        try
        {
            var response = await httpClient.GetFromJsonAsync<HomeTeamResponse>(
                $"{ApiBaseUrl}/teams/{teamId}");

            if (response?.Team == null)
            {
                HomeTeamNameLabel.Text = "Team unavailable";
                HomeTeamInfoLabel.Text = "Could not load team information.";
                return;
            }

            HomeTeamNameLabel.Text = response.Team.Name;
            HomeTeamInfoLabel.Text =
                $"Coach: {response.Team.CoachName ?? "Not assigned"}";
        }
        catch
        {
            HomeTeamNameLabel.Text = "Team unavailable";
            HomeTeamInfoLabel.Text = "Could not load team information.";
        }
    }

    private class HomeTeamResponse
    {
        [JsonPropertyName("team")]
        public HomeTeamInfo? Team { get; set; }
    }

    private class HomeTeamInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("coachName")]
        public string? CoachName { get; set; }
    }

    // ---------------- GREETING ----------------

    private void UpdateGreeting()
    {
        int hour = DateTime.Now.Hour;

        if (hour >= 5 && hour < 12)
            GreetingLabel.Text = "Good morning,";
        else if (hour >= 12 && hour < 17)
            GreetingLabel.Text = "Good afternoon,";
        else if (hour >= 17 && hour < 22)
            GreetingLabel.Text = "Good evening,";
        else
            GreetingLabel.Text = "Good night,";
    }

    // ---------------- WATER ----------------

    private async void OnWaterTapped(object sender, TappedEventArgs e)
    {
        string result = await DisplayPromptAsync(
            "Water intake",
            "How many liters of water did you drink today?",
            "Save",
            "Cancel",
            "Example: 2.5",
            keyboard: Keyboard.Numeric);

        if (string.IsNullOrWhiteSpace(result))
            return;

        if (double.TryParse(
                result.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out double amount)
            && amount >= 0)
        {
            waterConsumed = amount;
            UpdateWater();
        }
        else
        {
            await DisplayAlert(
                "Invalid value",
                "Please enter a valid number of liters.",
                "OK");
        }
    }

    private void UpdateWater()
    {
        WaterProgressLabel.Text = waterConsumed.HasValue
            ? $"Reported today: {waterConsumed.Value:0.##} L"
            : "No report today";
    }

    // ---------------- SLEEP ----------------

    private async void OnSleepTapped(object sender, TappedEventArgs e)
    {
        string result = await DisplayPromptAsync(
            "Sleep report",
            "How many hours did you sleep?",
            "Save",
            "Cancel",
            "Example: 7.5",
            keyboard: Keyboard.Numeric);

        if (string.IsNullOrWhiteSpace(result))
            return;

        if (double.TryParse(
                result.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out double amount)
            && amount >= 0)
        {
            sleepHours = amount;
            UpdateSleep();
        }
        else
        {
            await DisplayAlert(
                "Invalid value",
                "Please enter a valid number of hours.",
                "OK");
        }
    }

    private void UpdateSleep()
    {
        SleepProgressLabel.Text = sleepHours.HasValue
            ? $"Reported: {sleepHours.Value:0.##} hours"
            : "No report today";
    }

    // ---------------- EXERCISES ----------------

    private async void OnExerciseTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert(
            "Today's plan",
            "No exercises have been assigned yet.",
            "OK");
    }

    // ---------------- WEEKLY PROGRESS ----------------

    private void UpdateWeeklyProgress()
    {
        WeeklyPercentageLabel.Text = "—";
        WeeklyComparisonLabel.Text =
            "No weekly report data available yet.";
    }

    // ---------------- OTHER BUTTONS ----------------

    private async void OnViewTeamTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("PlayerTeams");
    }

    private async void OnViewPlanTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert(
            "Today's plan",
            "Your coach's training plan will appear here when it is available.",
            "OK");
    }

    private async void OnTacticsTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("Tactics");
    }

    private async void OnViewTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert(
            "View",
            "This page has not been connected yet.",
            "OK");
    }

    private async void OnBookTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert(
            "Book",
            "This page has not been connected yet.",
            "OK");
    }

    private async void OnYouTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert(
            "You",
            "This page has not been connected yet.",
            "OK");
    }
}