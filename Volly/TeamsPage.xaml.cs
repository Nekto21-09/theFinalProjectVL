using Microsoft.Maui.Controls.Shapes;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Volly;

public partial class TeamsPage : ContentPage
{
    private const string ApiBaseUrl = "http://localhost:5264";

    private readonly HttpClient httpClient = new();

    private bool isLoading;

    public TeamsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadTeamsAsync();
    }

    private async void OnDashboardTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//CoachHP");
    }

    private async void OnCreateTeamTapped(object sender, TappedEventArgs e)
    {
        if (isLoading)
            return;

        string? teamName = await DisplayPromptAsync(
            "Create team",
            "Enter your team name:",
            "Continue",
            "Cancel",
            "Team name",
            maxLength: 50,
            keyboard: Keyboard.Text);

        if (string.IsNullOrWhiteSpace(teamName))
            return;

        int coachId = Preferences.Get("CurrentUserId", 0);

        if (coachId <= 0)
        {
            await DisplayAlert(
                "Error",
                "Could not find the signed-in coach. Please log in again.",
                "OK");

            return;
        }

        try
        {
            isLoading = true;

            var request = new CreateTeamRequest
            {
                Name = teamName.Trim(),
                CoachId = coachId
            };

            HttpResponseMessage response = await httpClient.PostAsJsonAsync(
                $"{ApiBaseUrl}/teams",
                request);

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                ApiResponse? error =
                    JsonSerializer.Deserialize<ApiResponse>(result);

                await DisplayAlert(
                    "Could not create team",
                    error?.Message ?? "Something went wrong.",
                    "OK");

                return;
            }

            CreateTeamResponse? createResponse =
                JsonSerializer.Deserialize<CreateTeamResponse>(result);

            if (createResponse?.Team == null)
            {
                await DisplayAlert(
                    "Error",
                    "The server returned an invalid response.",
                    "OK");

                return;
            }

            // Reload the teams list after creating a team.
            await LoadTeamsAsync(forceReload: true);

            await DisplayAlert(
                "Team created!",
                $"Your team \"{createResponse.Team.Name}\" is ready.\n\n" +
                $"Invite code: {createResponse.Team.Code}\n\n" +
                "Share this code with your players so they can join.",
                "OK");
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
            await DisplayAlert(
                "Error",
                ex.Message,
                "OK");
        }
        finally
        {
            isLoading = false;
        }
    }

    private async Task LoadTeamsAsync(bool forceReload = false)
    {
        if (isLoading && !forceReload)
            return;

        // If another operation is already loading, do not reset its loading state.
        bool managesLoadingState = !isLoading;

        if (managesLoadingState)
            isLoading = true;

        try
        {
            int coachId = Preferences.Get("CurrentUserId", 0);

            if (coachId <= 0)
            {
                EmptyState.IsVisible = true;
                TeamsList.Children.Clear();
                return;
            }

            HttpResponseMessage response = await httpClient.GetAsync(
                $"{ApiBaseUrl}/coaches/{coachId}/teams");

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                EmptyState.IsVisible = true;
                TeamsList.Children.Clear();

                return;
            }

            TeamsResponse? teamsResponse =
                JsonSerializer.Deserialize<TeamsResponse>(result);

            List<TeamInfo> teams = teamsResponse?.Teams ?? new();

            TeamsList.Children.Clear();

            foreach (TeamInfo team in teams)
            {
                TeamsList.Children.Add(CreateTeamCard(team));
            }

            EmptyState.IsVisible = teams.Count == 0;
        }
        catch (HttpRequestException)
        {
            await DisplayAlert(
                "Connection Error",
                "Could not load your teams. Check that the server is running.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error",
                ex.Message,
                "OK");
        }
        finally
        {
            if (managesLoadingState)
                isLoading = false;
        }
    }

    private View CreateTeamCard(TeamInfo team)
    {
        var nameLabel = new Label
        {
            Text = team.Name,
            FontSize = 17,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.White
        };

        var playersLabel = new Label
        {
            Text = $"{team.PlayerCount} players",
            FontSize = 12,
            TextColor = Color.FromArgb("#8195B5")
        };

        var codeLabel = new Label
        {
            Text = $"Invite code: {team.Code}",
            FontSize = 13,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#9CCBFF")
        };

        var content = new VerticalStackLayout
        {
            Spacing = 8,
            Children =
        {
            nameLabel,
            playersLabel,
            codeLabel
        }
        };

        var card = new Border
        {
            Padding = 18,
            BackgroundColor = Color.FromArgb("#121D32"),
            Stroke = Color.FromArgb("#25344F"),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 20
            },
            Content = content
        };

        var tapGesture = new TapGestureRecognizer();

        tapGesture.Tapped += async (sender, e) =>
        {
            await Shell.Current.GoToAsync(
                $"CoachTeamDetailsPage?teamId={team.Id}");
        };

        card.GestureRecognizers.Add(tapGesture);

        return card;
    }

    private class CreateTeamRequest
    {
        public string Name { get; set; } = "";
        public int CoachId { get; set; }
    }

    private class CreateTeamResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("team")]
        public TeamInfo? Team { get; set; }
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
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("code")]
        public string Code { get; set; } = "";

        [JsonPropertyName("playerCount")]
        public int PlayerCount { get; set; }
    }

    private class ApiResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }
}