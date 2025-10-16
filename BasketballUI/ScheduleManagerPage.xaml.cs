using BasketballUI.Models;
using Newtonsoft.Json;
using System.Text;

namespace BasketballUI;

public partial class ScheduleManagerPage : ContentPage
{
	public ScheduleManagerPage()
	{
		InitializeComponent();
	}

    private void AddGameButton_Clicked(object sender, EventArgs e)
    {
        // Create text entry field

        var homeTeamIdTextField = new Entry
        {
            Placeholder = "Enter home team id"
        };

        var awayTeamIdTextField = new Entry
        {
            Placeholder = "Enter away team id"
        };

        var locationTextField = new Entry
        {
            Placeholder = "Enter location"
        };

        var gameDateTimeTextField = new Entry
        {
            Placeholder = "Enter date and time"
        };

        var saveAddGameButton = new Button
        {
            Text = "Save game info"
        };

        saveAddGameButton.Clicked += async (s, args) =>
        {
            string homeTeamIdtoAdd = homeTeamIdTextField.Text;
            string awayTeamIdtoAdd = awayTeamIdTextField.Text;
            string locationtoAdd = locationTextField.Text;
            string gameDateTimetoAdd = gameDateTimeTextField.Text;

            if (string.IsNullOrWhiteSpace(homeTeamIdtoAdd) || string.IsNullOrWhiteSpace(awayTeamIdtoAdd) || string.IsNullOrWhiteSpace(locationtoAdd) || string.IsNullOrWhiteSpace(gameDateTimetoAdd))
            {
                await DisplayAlert("Error", "No blank entries allowed, silly", "OK");
                return;
            }

            if (!int.TryParse(homeTeamIdtoAdd, out int convertedHomeTeamId) ||
                !int.TryParse(awayTeamIdtoAdd, out int convertedAwayTeamId) ||
                !DateTimeOffset.TryParse(gameDateTimetoAdd, out DateTimeOffset convertedGameDateTime))
            {
                await DisplayAlert("Error", "Invalid input format!", "OK");
                return;
            }

            var newGame = new
            {
                HomeTeamId = convertedHomeTeamId,
                AwayTeamId = convertedAwayTeamId,
                Location = locationtoAdd,
                GameDateTime = convertedGameDateTime
            };

            HttpClient client = new HttpClient();
            string apiUrl = "http://localhost:5132/api/Games"; 

            string json = JsonConvert.SerializeObject(newGame);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                HttpResponseMessage response = await client.PostAsync(apiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Success", $"Game scheduled successfully!", "OK");
                }
                else
                {
                    await DisplayAlert("Error", "Failed to schedule game. Are your inputs valid?", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Your connection ran away. You'd better go catch it", "OK");
            }

            ScheduleManagerPageLayout.Children.Remove(homeTeamIdTextField);
            ScheduleManagerPageLayout.Children.Remove(awayTeamIdTextField);
            ScheduleManagerPageLayout.Children.Remove(locationTextField);
            ScheduleManagerPageLayout.Children.Remove(gameDateTimeTextField);
            ScheduleManagerPageLayout.Children.Remove(saveAddGameButton);
        };
        ScheduleManagerPageLayout.Children.Add(homeTeamIdTextField);
        ScheduleManagerPageLayout.Children.Add(awayTeamIdTextField);
        ScheduleManagerPageLayout.Children.Add(locationTextField);
        ScheduleManagerPageLayout.Children.Add(gameDateTimeTextField);
        ScheduleManagerPageLayout.Children.Add(saveAddGameButton);
    }

    private void ViewScheduleButton_Clicked(object sender, EventArgs e)
    {
        var teamIdTextField = new Entry
        {
            Placeholder = "Enter team id (leave blank to view all schedules)"
        };

        var viewScheduleTextButton = new Button
        {
            Text = "View Schedule(s)"
        };

        viewScheduleTextButton.Clicked += async (s, args) =>
        {
            string teamIdToView = teamIdTextField.Text;
            HttpClient client = new HttpClient();
            string apiUrl = "http://localhost:5132/api/Games"; // Replace with actual API endpoint

            try
            {
                HttpResponseMessage response = await client.GetAsync(apiUrl);
                if (!response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Error", "Failed to retrieve schedules. Try again with better parameters.", "OK");
                    return;
                }

                string responseBody = await response.Content.ReadAsStringAsync();
                List<Game> allGames = JsonConvert.DeserializeObject<List<Game>>(responseBody);

                List<Game> filteredGames;

                if (string.IsNullOrWhiteSpace(teamIdToView))
                {
                    filteredGames = allGames;
                }
                else if (int.TryParse(teamIdToView, out int convertedTeamId))
                {
                    filteredGames = allGames
                        .Where(g => g.HomeTeamId == convertedTeamId || g.AwayTeamId == convertedTeamId)
                        .ToList();
                }
                else
                {
                    await DisplayAlert("Error", "Invalid team ID.", "OK");
                    return;
                }

                if (filteredGames.Count == 0)
                {
                    await DisplayAlert("Info", "No games found for the specified team.", "OK");
                }
                else
                {
                    string scheduleInfo = string.Join("\n", filteredGames.Select(g =>
                        $"Game ID: {g.Id}, Home: {g.HomeTeamId}, Away: {g.AwayTeamId}, Location: {g.Location}, Date: {g.GameDateTime}"));
                    await DisplayAlert("Schedule", scheduleInfo, "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Your connection is weak. It must've skipped leg day.", "OK");
            }

            ScheduleManagerPageLayout.Children.Remove(teamIdTextField);
            ScheduleManagerPageLayout.Children.Remove(viewScheduleTextButton);
        };
        ScheduleManagerPageLayout.Children.Add(teamIdTextField);
        ScheduleManagerPageLayout.Children.Add(viewScheduleTextButton);
    }

    private void EditGameButton_Clicked(object sender, EventArgs e)
    {
        var gameIdTextField = new Entry
        {
            Placeholder = "Enter game id"
        };

        var homeTeamIdTextField = new Entry
        {
            Placeholder = "Enter new home team id"
        };

        var awayTeamIdTextField = new Entry
        {
            Placeholder = "Enter new away team id"
        };

        var locationTextField = new Entry
        {
            Placeholder = "Enter new location"
        };

        var gameDateTimeTextField = new Entry
        {
            Placeholder = "Enter new date and time"
        };

        var saveEditGameButton = new Button
        {
            Text = "Save changes"
        };

        saveEditGameButton.Clicked += async (s, args) =>
        {
            string gameIdToChange = gameIdTextField.Text;
            string homeTeamIdToAdd = homeTeamIdTextField.Text;
            string awayTeamIdToAdd = awayTeamIdTextField.Text;
            string locationToAdd = locationTextField.Text;
            string gameDateTimeToAdd = gameDateTimeTextField.Text;

            if (string.IsNullOrWhiteSpace(gameIdToChange) ||
                string.IsNullOrWhiteSpace(homeTeamIdToAdd) ||
                string.IsNullOrWhiteSpace(awayTeamIdToAdd) ||
                string.IsNullOrWhiteSpace(locationToAdd) ||
                string.IsNullOrWhiteSpace(gameDateTimeToAdd))
            {
                await DisplayAlert("Error", "No blank entries allowed, silly", "OK");
                return;
            }

            if (!int.TryParse(gameIdToChange, out int convertedGameId) ||
                !int.TryParse(homeTeamIdToAdd, out int convertedHomeTeamId) ||
                !int.TryParse(awayTeamIdToAdd, out int convertedAwayTeamId))
            {
                await DisplayAlert("Error", "Invalid input. IDs must be numbers.", "OK");
                return;
            }

            DateTimeOffset convertedDateTime;
            if (!DateTimeOffset.TryParse(gameDateTimeToAdd, out convertedDateTime))
            {
                await DisplayAlert("Error", "Invalid date and time format.", "OK");
                return;
            }

            var updatedGame = new
            {
                Id = convertedGameId,
                HomeTeamId = convertedHomeTeamId,
                AwayTeamId = convertedAwayTeamId,
                Location = locationToAdd,
                GameDateTime = convertedDateTime
            };

            string apiUrl = $"http://localhost:5132/api/Games/{convertedGameId}"; // Replace with actual API URL
            HttpClient client = new HttpClient();
            string jsonBody = JsonConvert.SerializeObject(updatedGame);
            StringContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            try
            {
                HttpResponseMessage response = await client.PutAsync(apiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Success", $"Game with ID '{convertedGameId}' updated!", "OK");
                }
                else
                {
                    await DisplayAlert("Error", "Failed to update game.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "We couldn't find a connection", "OK");
            }

            // Remove UI elements after processing
            ScheduleManagerPageLayout.Children.Remove(gameIdTextField);
            ScheduleManagerPageLayout.Children.Remove(homeTeamIdTextField);
            ScheduleManagerPageLayout.Children.Remove(awayTeamIdTextField);
            ScheduleManagerPageLayout.Children.Remove(locationTextField);
            ScheduleManagerPageLayout.Children.Remove(gameDateTimeTextField);
            ScheduleManagerPageLayout.Children.Remove(saveEditGameButton);
        };
        ScheduleManagerPageLayout.Children.Add(gameIdTextField);
        ScheduleManagerPageLayout.Children.Add(homeTeamIdTextField);
        ScheduleManagerPageLayout.Children.Add(awayTeamIdTextField);
        ScheduleManagerPageLayout.Children.Add(locationTextField);
        ScheduleManagerPageLayout.Children.Add(gameDateTimeTextField);
        ScheduleManagerPageLayout.Children.Add(saveEditGameButton);
    }

    private void DeleteGameButton_Clicked(object sender, EventArgs e)
    {
        var gameIdTextField = new Entry
        {
            Placeholder = "Enter game id to be deleted"
        };

        var deleteGameButton = new Button
        {
            Text = "DELETE FOREVER (a long time)"
        };

        deleteGameButton.Clicked += async (s, args) =>
        {
            string gameIdToDelete = gameIdTextField.Text;

            if (string.IsNullOrWhiteSpace(gameIdToDelete))
            {
                await DisplayAlert("Error", "Game ID can't be empty, silly", "OK");
            }
            else
            {
                int convertedGameId = Convert.ToInt32(gameIdToDelete);

                // API Call to DELETE game
                HttpClient client = new HttpClient();
                HttpResponseMessage response = await client.DeleteAsync($"http://localhost:5132/api/Games/{convertedGameId}");

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Success", $"Game ID '{convertedGameId}' has been canceled forever! Bilitski rigged it anyway...", "OK");
                }
                else
                {
                    await DisplayAlert("Error", "Failed to delete game. Maybe Bilitski intervened?", "OK");
                }
            }

            ScheduleManagerPageLayout.Children.Remove(gameIdTextField);
            ScheduleManagerPageLayout.Children.Remove(deleteGameButton);
        };

        ScheduleManagerPageLayout.Children.Add(gameIdTextField);
        ScheduleManagerPageLayout.Children.Add(deleteGameButton);
    }
}