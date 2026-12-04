using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Volly;

public partial class CoachHp : ContentPage
{
    private const string ApiBaseUrl = "http://localhost:5264";

    private readonly HttpClient httpClient = new();

    private bool teamsTapAdded;

    public CoachHp()
    {
        InitializeComponent();
        UpdateDashboardHeader();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        UpdateDashboardHeader();
        AddTeamsNavigation();
        await LoadDashboardData();
    }

    private void AddTeamsNavigation()
    {
        if (teamsTapAdded)
            return;

        if (Content is not Layout rootLayout)
            return;

        Label? teamsLabel = FindTeamsLabel(rootLayout);

        if (teamsLabel?.Parent is VerticalStackLayout teamsLayout)
        {
            var tap = new TapGestureRecognizer();
            tap.Tapped += OnTeamsTapped;

            teamsLayout.GestureRecognizers.Add(tap);
            teamsTapAdded = true;
        }
    }

    private Label? FindTeamsLabel(Layout layout)
    {
        foreach (var child in layout.Children)
        {
            if (child is Label label &&
                label.Text == "Teams")
            {
                return label;
            }

            if (child is Layout childLayout)
            {
                Label? found = FindTeamsLabel(childLayout);

                if (found != null)
                    return found;
            }
        }

        return null;
    }

    private async void OnTeamsTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("Teams");
    }

    private void UpdateDashboardHeader()
    {
        DateLabel.Text = DateTime.Now
            .ToString(
                "dddd, dd MMMM",
                CultureInfo.GetCultureInfo("en-US"))
            .ToUpperInvariant();

        int hour = DateTime.Now.Hour;

        string greeting;

        if (hour >= 5 && hour < 12)
            greeting = "GOOD MORNING";
        else if (hour >= 12 && hour < 17)
            greeting = "GOOD AFTERNOON";
        else if (hour >= 17 && hour < 22)
            greeting = "GOOD EVENING";
        else
            greeting = "GOOD NIGHT";

        string name = Preferences.Get("CurrentUserName", "Coach");

        WelcomeLabel.Text = $"{greeting}, {name.ToUpperInvariant()}";
        InitialsLabel.Text = GetInitials(name);
    }

    private async Task LoadDashboardData()
    {
        int coachId = Preferences.Get("CurrentUserId", 0);

        if (coachId <= 0)
        {
            ShowDashboardError("Please log in again");
            return;
        }

        try
        {
            var response = await httpClient.GetFromJsonAsync<TeamsResponse>(
                $"{ApiBaseUrl}/coaches/{coachId}/teams");

            if (response == null ||
                !response.Success ||
                response.Teams == null)
            {
                ShowDashboardError("Could not load data");
                return;
            }

            int teamCount = response.Teams.Count;
            int playerCount = response.Teams.Sum(team => team.PlayerCount);

            TeamsCountLabel.Text = teamCount.ToString();
            PlayersCountLabel.Text = playerCount.ToString();

            TeamsDescriptionLabel.Text = teamCount == 0
                ? "Create your first team"
                : teamCount == 1
                    ? "1 team created"
                    : $"{teamCount} teams created";

            PlayersDescriptionLabel.Text = playerCount == 0
                ? "No players yet"
                : playerCount == 1
                    ? "1 player across your teams"
                    : $"{playerCount} players across your teams";
        }
        catch
        {
            ShowDashboardError("Could not connect to server");
        }
    }

    private void ShowDashboardError(string message)
    {
        PlayersCountLabel.Text = "—";
        PlayersDescriptionLabel.Text = message;

        TeamsCountLabel.Text = "—";
        TeamsDescriptionLabel.Text = message;
    }

    private string GetInitials(string name)
    {
        string[] parts = name.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
            return "CO";

        if (parts.Length == 1)
            return parts[0].Substring(0, 1).ToUpperInvariant();

        return $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant();
    }

    private class TeamsResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("teams")]
        public List<TeamInfo>? Teams { get; set; }
    }

    private class TeamInfo
    {
        [JsonPropertyName("playerCount")]
        public int PlayerCount { get; set; }
    }
}