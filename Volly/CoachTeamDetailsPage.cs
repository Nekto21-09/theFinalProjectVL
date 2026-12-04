using Microsoft.Maui.Controls.Shapes;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Volly;

public class CoachTeamDetailsPage : ContentPage, IQueryAttributable
{
    private const string ApiBaseUrl = "http://localhost:5264";

    private int teamId;
    private bool isLoading;

    private readonly Label teamNameLabel = new()
    {
        FontSize = 28,
        FontAttributes = FontAttributes.Bold,
        TextColor = Colors.White
    };

    private readonly Label teamCodeLabel = new()
    {
        FontSize = 15,
        FontAttributes = FontAttributes.Bold,
        TextColor = Color.FromArgb("#9CCBFF")
    };

    private readonly Label coachLabel = new()
    {
        FontSize = 14,
        TextColor = Color.FromArgb("#8195B5")
    };

    private readonly Label playersCountLabel = new()
    {
        FontSize = 20,
        FontAttributes = FontAttributes.Bold,
        TextColor = Colors.White
    };

    private readonly VerticalStackLayout playersList = new()
    {
        Spacing = 12
    };

    public CoachTeamDetailsPage()
    {
        Title = "Team";
        BackgroundColor = Color.FromArgb("#080E20");

        var backButton = new Button
        {
            Text = "← Back",
            BackgroundColor = Colors.Transparent,
            TextColor = Color.FromArgb("#9CCBFF"),
            HorizontalOptions = LayoutOptions.Start
        };

        backButton.Clicked += async (sender, e) =>
        {
            await Shell.Current.GoToAsync("..");
        };

        var headerLabel = new Label
        {
            Text = "TEAM MANAGEMENT",
            FontSize = 12,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#8EAEFF")
        };

        var detailsCard = new Border
        {
            Padding = 20,
            BackgroundColor = Color.FromArgb("#121D32"),
            Stroke = Color.FromArgb("#25344F"),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 20
            },
            Content = new VerticalStackLayout
            {
                Spacing = 12,
                Children =
                {
                    teamNameLabel,
                    teamCodeLabel,
                    coachLabel
                }
            }
        };

        var playersHeader = new Label
        {
            Text = "Team players",
            FontSize = 22,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.White
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(25, 30),
                Spacing = 20,
                Children =
                {
                    backButton,
                    headerLabel,
                    detailsCard,
                    playersCountLabel,
                    playersHeader,
                    playersList
                }
            }
        };
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("teamId", out var value) &&
            int.TryParse(value?.ToString(), out int id))
        {
            teamId = id;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (teamId > 0)
        {
            await LoadTeamAsync();
        }
    }

    private async Task LoadTeamAsync()
    {
        if (isLoading)
            return;

        isLoading = true;

        try
        {
            using HttpClient httpClient = new();

            HttpResponseMessage response = await httpClient.GetAsync(
                $"{ApiBaseUrl}/teams/{teamId}");

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                await DisplayAlert(
                    "Error",
                    "Could not load team information.",
                    "OK");

                return;
            }

            TeamApiResponse? data =
                JsonSerializer.Deserialize<TeamApiResponse>(result);

            if (data?.Team == null)
            {
                await DisplayAlert(
                    "Error",
                    "Team information was not found.",
                    "OK");

                return;
            }

            TeamInfo team = data.Team;

            teamNameLabel.Text = team.Name;
            teamCodeLabel.Text = $"Invite code: {team.Code}";
            coachLabel.Text = $"Coach: {team.CoachName ?? "Unknown"}";

            List<PlayerInfo> players = team.Players ?? new();

            playersCountLabel.Text = $"{players.Count} players";

            playersList.Children.Clear();

            if (players.Count == 0)
            {
                playersList.Children.Add(new Label
                {
                    Text = "No players have joined this team yet.",
                    FontSize = 14,
                    TextColor = Color.FromArgb("#8195B5")
                });
            }
            else
            {
                foreach (PlayerInfo player in players)
                {
                    playersList.Children.Add(CreatePlayerCard(player));
                }
            }
        }
        catch (HttpRequestException)
        {
            await DisplayAlert(
                "Connection Error",
                "Could not connect to the Volly server.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            isLoading = false;
        }
    }

    private View CreatePlayerCard(PlayerInfo player)
    {
        var content = new VerticalStackLayout
        {
            Spacing = 5,
            Children =
            {
                new Label
                {
                    Text = player.Name,
                    FontSize = 16,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Colors.White
                },
                new Label
                {
                    Text = $"Player ID: {player.Id}",
                    FontSize = 12,
                    TextColor = Color.FromArgb("#8195B5")
                }
            }
        };

        return new Border
        {
            Padding = 16,
            BackgroundColor = Color.FromArgb("#121D32"),
            Stroke = Color.FromArgb("#25344F"),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 16
            },
            Content = content
        };
    }

    private class TeamApiResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("team")]
        public TeamInfo? Team { get; set; }
    }

    private class TeamInfo
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("code")]
        public string Code { get; set; } = "";

        [JsonPropertyName("coachName")]
        public string? CoachName { get; set; }

        [JsonPropertyName("players")]
        public List<PlayerInfo>? Players { get; set; }
    }

    private class PlayerInfo
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = "";
    }
}