namespace Volly;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(
         "CoachTeamDetailsPage",
         typeof(CoachTeamDetailsPage));

        Routing.RegisterRoute("SignupPage", typeof(SignupPage));
        Routing.RegisterRoute("LoginPage", typeof(LoginPage));
        Routing.RegisterRoute("PlayerHP", typeof(PlayerHP));
        Routing.RegisterRoute("Tactics", typeof(Tactics));
        Routing.RegisterRoute("Teams", typeof(TeamsPage));
        Routing.RegisterRoute("PlayerTeams", typeof(PlayerTeams));
    }
}