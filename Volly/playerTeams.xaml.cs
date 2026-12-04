using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Volly;

public partial class PlayerTeams : ContentPage
{
    private const string ApiBaseUrl = "http://localhost:5264";
    private readonly HttpClient httpClient = new();

    public PlayerTeams()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTeamAsync();
    }

    private async Task LoadTeamAsync()
    {
        int teamId = Preferences.Get("CurrentUserTeamId", 0);

        if (teamId <= 0)
        {
            TeamNameLabel.Text = "No team found";
            TeamCodeLabel.Text = "You are not connected to a team.";
            CoachLabel.Text = "";
            PlayersList.Children.Clear();
            return;
        }

        try
        {
            var response = await httpClient.GetFromJsonAsync<TeamResponse>(
                $"{ApiBaseUrl}/teams/{teamId}");

            if (response?.Team == null)
            {
                TeamNameLabel.Text = "Could not load team";
                return;
            }

            TeamNameLabel.Text = response.Team.Name;
            TeamCodeLabel.Text = $"Invite code: {response.Team.Code}";
            CoachLabel.Text = $"Coach: {response.Team.CoachName ?? "Not assigned"}";

            PlayersList.Children.Clear();

            if (response.Team.Players.Count == 0)
            {
                PlayersList.Children.Add(new Label
                {
                    Text = "No players yet",
                    TextColor = Color.FromArgb("#A8B5CC"),
                    FontSize = 13
                });
            }
            else
            {
                foreach (var player in response.Team.Players)
                {
                    PlayersList.Children.Add(new Label
                    {
                        Text = player.Name,
                        TextColor = Colors.White,
                        FontSize = 14,
                        Margin = new Thickness(0, 4)
                    });
                }
            }
        }
        catch (HttpRequestException)
        {
            await DisplayAlert(
                "Connection error",
                "Could not connect to the Volly server. Make sure it is running.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnBackTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private class TeamResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("team")]
        public TeamInfo? Team { get; set; }
    }

    private class TeamInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("code")]
        public string Code { get; set; } = "";

        [JsonPropertyName("coachName")]
        public string? CoachName { get; set; }

        [JsonPropertyName("players")]
        public List<PlayerInfo> Players { get; set; } = new();
    }

    private class PlayerInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";
    }
}