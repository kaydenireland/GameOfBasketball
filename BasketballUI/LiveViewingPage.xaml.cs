using BasketballUI.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace BasketballUI
{
    public partial class LiveViewingPage : ContentPage
    {
        private Entry gameNameEntry;
        private Button confirmButton;
        private Label homeTeamLabel;
        private Label awayTeamLabel;
        private Label homeScoreDisplayLabel;
        private Label awayScoreDisplayLabel;
        private VerticalStackLayout gameInfoLayout;

        public LiveViewingPage()
        {
            InitializeComponent();
            Title = "Live Game View";

            gameNameEntry = new Entry { Placeholder = "Enter Game Name" };
            confirmButton = new Button { Text = "Confirm" };
            confirmButton.Clicked += ConfirmButton_Clicked;

            gameInfoLayout = new VerticalStackLayout
            {
                IsVisible = false,
                Padding = 20
            };

            Content = new VerticalStackLayout
            {
                Padding = 20,
                Children =
                {
                    gameNameEntry,
                    confirmButton,
                    gameInfoLayout
                }
            };
        }

        private async void ConfirmButton_Clicked(object sender, EventArgs e)
        {
            string gameName = gameNameEntry.Text?.Trim();
            int adjustgameName = Convert.ToInt32(gameName);
            if (!string.IsNullOrEmpty(gameName))
            {
                try
                {
                    var gameData = await GetGameData(gameName);
                    if (gameData != null)
                    {
                        ShowGameInfo(gameData.HomeTeam, gameData.AwayTeam, gameData.HomeScore, gameData.AwayScore);
                    }
                    else
                    {
                        await DisplayAlert("Error", "Game not found", "OK");
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", ex.Message, "OK");
                }
            }
            else
            {
                await DisplayAlert("Error", "Please enter a valid game name", "OK");
            }
        }

        private void ShowGameInfo(string homeTeam, string awayTeam, int homeScore, int awayScore)
        {
            gameInfoLayout.Children.Clear();

            var teamsLayout = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
                }
            };

            homeTeamLabel = new Label { Text = homeTeam, FontSize = 20, HorizontalOptions = LayoutOptions.Center };
            awayTeamLabel = new Label { Text = awayTeam, FontSize = 20, HorizontalOptions = LayoutOptions.Center };
            homeScoreDisplayLabel = new Label { Text = homeScore.ToString(), FontSize = 24, HorizontalOptions = LayoutOptions.Center };
            awayScoreDisplayLabel = new Label { Text = awayScore.ToString(), FontSize = 24, HorizontalOptions = LayoutOptions.Center };

            teamsLayout.Add(homeTeamLabel, 0, 0);
            teamsLayout.Add(awayTeamLabel, 1, 0);
            teamsLayout.Add(homeScoreDisplayLabel, 0, 1);
            teamsLayout.Add(awayScoreDisplayLabel, 1, 1);

            gameInfoLayout.Children.Add(teamsLayout);
            gameInfoLayout.IsVisible = true;
        }

        private async Task<GameData?> GetGameData(string gameName)
        {
            try
            {
                using var httpClient = new HttpClient();
                var response = await httpClient.GetAsync($"http://localhost:5132/api/Games?id={gameName}");

                if (response.IsSuccessStatusCode)
                {
                    var gameDataJson = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<GameData>(gameDataJson);
                }
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
            }
            return null;
        }

        private class GameData
        {
            public string HomeTeam { get; set; }
            public string AwayTeam { get; set; }
            public int HomeScore { get; set; }
            public int AwayScore { get; set; }
        }
    }
}