using BasketballUI.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace BasketballUI
{
    public partial class LiveScoringPage : ContentPage
    {
        private VerticalStackLayout mainLayout;
        private Entry gameNameEntry;
        private Button submitGameButton;

        public LiveScoringPage()
        {
            InitializeComponent();
            SetupInitialUI();
        }

        private void SetupInitialUI()
        {
            mainLayout = new VerticalStackLayout
            {
                Padding = 20,
                Spacing = 10
            };

            gameNameEntry = new Entry
            {
                Placeholder = "Enter game id"
            };

            submitGameButton = new Button
            {
                Text = "Start Game"
            };

            submitGameButton.Clicked += SubmitGameButton_Clicked;

            mainLayout.Children.Add(gameNameEntry);
            mainLayout.Children.Add(submitGameButton);

            Content = new ScrollView { Content = mainLayout };
        }

        private async void SubmitGameButton_Clicked(object sender, EventArgs e)
        {
            string gameIdtoScore = gameNameEntry.Text;
            if (string.IsNullOrWhiteSpace(gameIdtoScore))
            {
                await DisplayAlert("Error", "Game id cannot be empty!", "OK");
                return;
            }
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync($"http://localhost:5132/api/Games/{gameIdtoScore}");

            if (!response.IsSuccessStatusCode)
            {
                // Game does not exist
                await DisplayAlert("Error", "Game not found. Please enter a valid game ID.", "OK");
            }
            else
            {
                int convertedGameId = Convert.ToInt32(gameIdtoScore);
                mainLayout.Children.Clear(); // Clear previous UI
                await SetupScoringUI(convertedGameId);
            }
        }

        private async Task SetupScoringUI(int gameId)
        {
            var teamsLayout = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
                }
            };

            var homeTeamEntry = new Label { Text = "Our Team" };
            var awayTeamEntry = new Label { Text = "Opponent Team" };
            var homeScoreLabel = new Label { Text = "0", FontSize = 24, HorizontalOptions = LayoutOptions.Center };
            var awayScoreLabel = new Label { Text = "0", FontSize = 24, HorizontalOptions = LayoutOptions.Center };

            teamsLayout.Add(homeTeamEntry, 0, 0);
            teamsLayout.Add(awayTeamEntry, 1, 0);
            teamsLayout.Add(homeScoreLabel, 0, 1);
            teamsLayout.Add(awayScoreLabel, 1, 1);


            mainLayout.Children.Add(teamsLayout);

            int ourScore = 0;
            int opponentScore = 0;


            var scoringLayout = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
                },
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                }
            };

            var homeScoringLayout = new VerticalStackLayout
            {
                HorizontalOptions = LayoutOptions.Center
            };

            homeScoringLayout.Children.Add(CreateScoringButton("2PT Make", Colors.Green, async () =>
            {
                await UpdateScore(gameId, "home", 2);
                homeScoreLabel.Text = (int.Parse(homeScoreLabel.Text) + 2).ToString();
            }));

            homeScoringLayout.Children.Add(CreateScoringButton("3PT Make", Colors.Green, async () =>
            {
                await UpdateScore(gameId, "home", 3);
                homeScoreLabel.Text = (int.Parse(homeScoreLabel.Text) + 3).ToString();
            }));

            homeScoringLayout.Children.Add(CreateScoringButton("FT Make", Colors.Green, async () =>
            {
                await UpdateScore(gameId, "home", 1);
                homeScoreLabel.Text = (int.Parse(homeScoreLabel.Text) + 1).ToString();
            }));


            homeScoringLayout.Children.Add(CreateScoringButton("2PT Miss", Colors.Red, null));
            homeScoringLayout.Children.Add(CreateScoringButton("3PT Miss", Colors.Red, null));
            homeScoringLayout.Children.Add(CreateScoringButton("FT Miss", Colors.Red, null));


            var awayScoringLayout = new VerticalStackLayout
            {
                HorizontalOptions = LayoutOptions.Center
            };

            awayScoringLayout.Children.Add(CreateScoringButton("2PT Make", Colors.Green, async () =>
            {
                await UpdateScore(gameId, "away", 2);
                awayScoreLabel.Text = (int.Parse(awayScoreLabel.Text) + 2).ToString();
            }));

            awayScoringLayout.Children.Add(CreateScoringButton("3PT Make", Colors.Green, async () =>
            {
                await UpdateScore(gameId, "away", 3);
                awayScoreLabel.Text = (int.Parse(awayScoreLabel.Text) + 3).ToString();
            }));

            awayScoringLayout.Children.Add(CreateScoringButton("FT Make", Colors.Green, async () =>
            {
                await UpdateScore(gameId, "away", 1);
                awayScoreLabel.Text = (int.Parse(awayScoreLabel.Text) + 1).ToString();
            }));

            awayScoringLayout.Children.Add(CreateScoringButton("2PT Miss", Colors.Red, null));
            awayScoringLayout.Children.Add(CreateScoringButton("3PT Miss", Colors.Red, null));
            awayScoringLayout.Children.Add(CreateScoringButton("FT Miss", Colors.Red, null));



            scoringLayout.Add(homeScoringLayout, 0, 0);
            scoringLayout.Add(awayScoringLayout, 1, 0);

            mainLayout.Children.Add(scoringLayout);

            // Stats buttons (for one team only)
            var statsLayout = new Grid
            {
                ColumnDefinitions =
            {
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
            },
                RowDefinitions =
            {
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Auto }
            }
            };

            statsLayout.Add(CreateDefaultButton("Steal"), 0, 0);
            statsLayout.Add(CreateDefaultButton("Turnover"), 1, 0);
            statsLayout.Add(CreateDefaultButton("Assist"), 2, 0);
            statsLayout.Add(CreateDefaultButton("Foul"), 3, 0);
            statsLayout.Add(CreateDefaultButton("Block"), 0, 1);
            statsLayout.Add(CreateDefaultButton("Off Rebound"), 1, 1);
            statsLayout.Add(CreateDefaultButton("Def Rebound"), 2, 1);

            mainLayout.Children.Add(statsLayout);

            var enterPlayer = new Entry {
                Placeholder = "PlayerID to give stat to"
            };

            mainLayout.Children.Add(enterPlayer);
            var confirmPlayer = new Button
            {
                Text = "Confirm player choice"
            };
            mainLayout.Children.Add(confirmPlayer);
        }

        

        private Button CreateDefaultButton(string text)
        {
            return new Button
            {
                Text = text,
                FontSize = 8,
                Padding = new Thickness(3)
            };
        }
        

        private Button CreateScoringButton(string text, Color color, Action onClickAction)
        {
            var button = new Button
            {
                Text = text,
                BackgroundColor = color,
                FontSize = 10,
                Padding = new Thickness(5)
            };

            button.Clicked += (s, e) => onClickAction();

            return button;
        }

        private async Task UpdateScore(int gameId, string team, int points)
        {
            try
            {
                using var httpClient = new HttpClient();
                var scoreUpdate = new { Team = team, Points = points };
                var jsonContent = JsonConvert.SerializeObject(scoreUpdate);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync($"http://localhost:5132/api/Games/{gameId}", content);


            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }
}
