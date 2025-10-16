using BasketballUI.Models;
using Newtonsoft.Json;
using System.Text;
using System.Threading.Tasks;

namespace BasketballUI;

public partial class TeamManagerPage : ContentPage
{
	public TeamManagerPage()
	{
		InitializeComponent();
	}

    private void AddTeamButton_Clicked(object sender, EventArgs e)
    {
        // Create text entry field

        var teamNameTextField = new Entry
        {
            Placeholder = "Enter team name"
        };

        var saveAddTeamNameTextButton = new Button
        {
            Text = "Save team name"
        };

        saveAddTeamNameTextButton.Clicked += async (s, args) =>
        {
            string teamNametoAdd = teamNameTextField.Text;

            if (string.IsNullOrWhiteSpace(teamNametoAdd))
            {
                await DisplayAlert("Error", "Team name can't be empty, silly", "OK");
                TeamManagerPageLayout.Children.Remove(teamNameTextField);
                TeamManagerPageLayout.Children.Remove(saveAddTeamNameTextButton);
            }
            else
            {
                
                var newTeam = new Team
                {
                    TeamName = teamNametoAdd
                };

                try
                {
                    // Make API call
                    var httpClient = new HttpClient();
                    var jsonContent = JsonConvert.SerializeObject(newTeam);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync("http://localhost:5132/api/Teams", content);

                    if (response.IsSuccessStatusCode)
                    {
                        await DisplayAlert("Success", $"Team '{teamNametoAdd}' added!", "OK");
                    }
                    else
                    {
                        await DisplayAlert("Error", "There was an error adding the team. Did you contact your ISP?", "OK");
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", "Something went terribly terribly wrong! Do you even have internet??", "OK");
                }
                finally
                {
                    TeamManagerPageLayout.Children.Remove(teamNameTextField);
                    TeamManagerPageLayout.Children.Remove(saveAddTeamNameTextButton);
                }
                
            }
        };
        TeamManagerPageLayout.Children.Add(teamNameTextField);
        TeamManagerPageLayout.Children.Add(saveAddTeamNameTextButton);
    }

    private void ViewTeamButton_Clicked(object sender, EventArgs e)
    {
        var teamIdTextField = new Entry
        {
            Placeholder = "Enter team id (leave blank to view all teams)"
        };

        var viewTeamTextButton = new Button
        {
            Text = "View Team(s)"
        };

        viewTeamTextButton.Clicked += async (s, args) =>
        {
            string teamIdToView = teamIdTextField.Text;

            if (string.IsNullOrWhiteSpace(teamIdToView))
            {
                // View all teams
                try
                {
                    var httpClient = new HttpClient();
                    var response = await httpClient.GetAsync("http://localhost:5132/api/Teams");

                    if (response.IsSuccessStatusCode)
                    {
                        var teamsJson = await response.Content.ReadAsStringAsync();
                        var teams = JsonConvert.DeserializeObject<List<Team>>(teamsJson);
                        // Display the teams (ID and name)
                        var teamDetails = string.Join("\n", teams.Select(t => $"ID: {t.Id} - Name: {t.TeamName}"));
                        await DisplayAlert("All Teams", teamDetails, "OK");
                    }
                    else
                    {
                        await DisplayAlert("Error", "Failed to retrieve teams. Try contacting your ISP.", "OK");
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", "You made a mistake! Did you try unplugging your router and plugging it back in?", "OK");
                }
                
            }
            else
            {
                // View a specific team by ID
                if (int.TryParse(teamIdToView, out int teamId))
                {
                    try
                    {
                        var httpClient = new HttpClient();
                        var response = await httpClient.GetAsync($"http://localhost:5132/api/Teams/{teamId}");

                        if (response.IsSuccessStatusCode)
                        {
                            var teamJson = await response.Content.ReadAsStringAsync();
                            var team = JsonConvert.DeserializeObject<Team>(teamJson);
                            // Display the team info
                            await DisplayAlert("Team Info", $"ID: {team.Id}\nName: {team.TeamName}", "OK");
                        }
                        else
                        {
                            await DisplayAlert("Error", $"No team found with ID {teamId}. Are you sure it exists?", "OK");
                        }
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", "You don't have connection. Please try having connection.", "OK");
                    }
                }
                else
                {
                    await DisplayAlert("Error", "Invalid team ID entered. Please enter a valid number.", "OK");
                }
            }

            TeamManagerPageLayout.Children.Remove(teamIdTextField);
            TeamManagerPageLayout.Children.Remove(viewTeamTextButton);
        };
        TeamManagerPageLayout.Children.Add(teamIdTextField);
        TeamManagerPageLayout.Children.Add(viewTeamTextButton);
    }

    private void EditTeamButton_Clicked(object sender, EventArgs e)
    {
        var teamIdTextField = new Entry
        {
            Placeholder = "Enter team id"
        };

        var teamNameTextField = new Entry
        {
            Placeholder = "Enter new team name"
        };

        var saveChangesButton = new Button
        {
            Text = "Save team name"
        };

        saveChangesButton.Clicked += async (s, args) =>
        {
            string newTeamName = teamNameTextField.Text;
            string teamIdToEdit = teamIdTextField.Text;

            if (string.IsNullOrWhiteSpace(newTeamName) || string.IsNullOrWhiteSpace(teamIdToEdit))
            {
                await DisplayAlert("Error", "No blank entries allowed, silly", "OK");
                TeamManagerPageLayout.Children.Remove(teamNameTextField);
                TeamManagerPageLayout.Children.Remove(teamIdTextField);
                TeamManagerPageLayout.Children.Remove(saveChangesButton);
            }
            else
            {
                // Convert teamIdToEdit to an integer
                if (int.TryParse(teamIdToEdit, out int teamId))
                {
                    var updatedTeam = new Team
                    {
                        Id = teamId,
                        TeamName = newTeamName
                    };

                    try
                    {
                        var httpClient = new HttpClient();
                        var jsonContent = JsonConvert.SerializeObject(updatedTeam);
                        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                        // PUT request to update the team
                        var response = await httpClient.PutAsync($"http://localhost:5132/api/Teams/{teamId}", content);

                        if (response.IsSuccessStatusCode)
                        {
                            await DisplayAlert("Success", $"Team ID {teamId} name changed to '{newTeamName}'!", "OK");
                        }
                        else
                        {
                            await DisplayAlert("Error", "Failed to update team. Please do it correctly next time.", "OK");
                        }
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", "No connection. Are you on an airplane?", "OK");
                    }
                }
                else
                {
                    await DisplayAlert("Error", "Invalid team ID entered. Please enter a valid number.", "OK");
                }
                
                TeamManagerPageLayout.Children.Remove(teamNameTextField);
                TeamManagerPageLayout.Children.Remove(teamIdTextField);
                TeamManagerPageLayout.Children.Remove(saveChangesButton);
            }
        };
        TeamManagerPageLayout.Children.Add(teamNameTextField);
        TeamManagerPageLayout.Children.Add(teamIdTextField);
        TeamManagerPageLayout.Children.Add(saveChangesButton);
    }

    private void DeleteTeamButton_Clicked(object sender, EventArgs e)
    {
        var teamIdTextField = new Entry
        {
            Placeholder = "Enter team id to be deleted"
        };

        var saveDeleteTextButton = new Button
        {
            Text = "DELETE FOREVER (a long time)"
        };

        saveDeleteTextButton.Clicked += async (s, args) =>
        {
            string teamIDToDelete = teamIdTextField.Text;

            if (string.IsNullOrWhiteSpace(teamIDToDelete))
            {
                await DisplayAlert("Error", "Team id can't be empty, silly", "OK");
                TeamManagerPageLayout.Children.Remove(teamIdTextField);
                TeamManagerPageLayout.Children.Remove(saveDeleteTextButton);
            }
            else
            {
                // Convert the entered team ID to an integer
                if (int.TryParse(teamIDToDelete, out int teamId))
                {
                    try
                    {
                        var httpClient = new HttpClient();

                        // DELETE request to remove the team
                        var response = await httpClient.DeleteAsync($"http://localhost:5132/api/Teams/{teamId}");

                        if (response.IsSuccessStatusCode)
                        {
                            await DisplayAlert("Success", $"Team ID {teamId} has been deleted forever! How sad :(", "OK");
                        }
                        else
                        {
                            await DisplayAlert("Error", $"Failed to delete team with ID {teamId}. Please try again.", "OK");
                        }
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", "Your connection has aged like milk. Please check your internet connection.", "OK");
                    }
                }
                else
                {
                    await DisplayAlert("Error", "Invalid team ID entered. Please enter a valid number.", "OK");
                }

                TeamManagerPageLayout.Children.Remove(teamIdTextField);
                TeamManagerPageLayout.Children.Remove(saveDeleteTextButton);
            }
        };
        TeamManagerPageLayout.Children.Add(teamIdTextField);
        TeamManagerPageLayout.Children.Add(saveDeleteTextButton);
    }

    private void AddPlayerButton_Clicked(object sender, EventArgs e)
    {
        var playerFirstNameTextField = new Entry
        {
            Placeholder = "Enter player first name"
        };

        var playerLastNameTextField = new Entry
        {
            Placeholder = "Enter player last name"
        };

        var playerTeamIdTextField = new Entry
        {
            Placeholder = "Enter player team id",
            Keyboard = Keyboard.Numeric
        };

        var saveAddPlayerInfoButton = new Button
        {
            Text = "Save player info"
        };

        saveAddPlayerInfoButton.Clicked += async (s, args) =>
        {
            string playerFirstNametoAdd = playerFirstNameTextField.Text;
            string playerLastNametoAdd = playerLastNameTextField.Text;
            string teamIdtoAdd = playerTeamIdTextField.Text;

            if (string.IsNullOrWhiteSpace(playerFirstNametoAdd) || string.IsNullOrWhiteSpace(playerLastNametoAdd) || string.IsNullOrWhiteSpace(teamIdtoAdd))
            {
                await DisplayAlert("Error", "No blank entries allowed, silly", "OK");
                return;
            }

            int convertedTeamId;
            if (!int.TryParse(teamIdtoAdd, out convertedTeamId))
            {
                await DisplayAlert("Error", "Invalid team ID format", "OK");
                return;
            }

            // Create new player object
            var newPlayer = new Player
            {
                FirstName = playerFirstNametoAdd,
                LastName = playerLastNametoAdd
            };

            HttpClient httpClient = new HttpClient();
            int playerId = -1; // Initialize to an invalid ID to track issues

            try
            {
                // Step 1: Add Player
                var playerJson = JsonConvert.SerializeObject(newPlayer);
                var playerContent = new StringContent(playerJson, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync("http://localhost:5132/api/Players", playerContent);

                if (!response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Error", "Failed to add player. Please try again.", "OK");
                    return;
                }

                // Extract the newly created Player ID
                string responseBody = await response.Content.ReadAsStringAsync();

                try
                {
                    var createdPlayer = JsonConvert.DeserializeObject<PlayerInfo>(responseBody);
                    if (createdPlayer != null && createdPlayer.Id > 0)
                    {
                        playerId = createdPlayer.Id; // Correctly extract the Player ID
                    }
                    else
                    {
                        await DisplayAlert("Error", "Failed to retrieve player ID. Blame the terrible API designers.", "OK");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", "Failed to read response", "OK");
                    return;
                }

                // Step 2: Assign Player to Team
                var playerTeam = new PlayerTeam
                {
                    PlayerId = playerId,
                    TeamId = convertedTeamId
                };

                var playerTeamJson = JsonConvert.SerializeObject(playerTeam);
                var playerTeamContent = new StringContent(playerTeamJson, Encoding.UTF8, "application/json");

                var assignResponse = await httpClient.PostAsync("http://localhost:5132/api/PlayerTeams", playerTeamContent);

                if (!assignResponse.IsSuccessStatusCode)
                {
                    // **ROLLBACK**: Remove the player from the database if team assignment fails
                    await httpClient.DeleteAsync($"http://localhost:5132/api/Players/{playerId}");
                    await DisplayAlert("Error", "Failed to assign player to team. Player was removed.", "OK");
                    return;
                }

                await DisplayAlert("Success", $"Player '{playerFirstNametoAdd} {playerLastNametoAdd}' added and assigned to team {convertedTeamId}!", "OK");
            }
            catch (Exception ex)
            {
                if (playerId > 0)
                {
                    // **ROLLBACK**: Remove the player from the database if an error occurs before team assignment
                    await httpClient.DeleteAsync($"http://localhost:5132/api/Players/{playerId}");
                }

                await DisplayAlert("Error", "Uh oh! You aren't connected!", "OK");
            }
            finally
            {
                // Cleanup UI elements
                TeamManagerPageLayout.Children.Remove(playerFirstNameTextField);
                TeamManagerPageLayout.Children.Remove(playerLastNameTextField);
                TeamManagerPageLayout.Children.Remove(playerTeamIdTextField);
                TeamManagerPageLayout.Children.Remove(saveAddPlayerInfoButton);
            }
        };

        TeamManagerPageLayout.Children.Add(playerFirstNameTextField);
        TeamManagerPageLayout.Children.Add(playerLastNameTextField);
        TeamManagerPageLayout.Children.Add(playerTeamIdTextField);
        TeamManagerPageLayout.Children.Add(saveAddPlayerInfoButton);
    }

    private void ViewPlayerButton_Clicked(object sender, EventArgs e)
    {
        var playerIdTextField = new Entry
        {
            Placeholder = "Enter PlayerTeam ID (leave blank to view all)",
            Keyboard = Keyboard.Numeric
        };

        var viewPlayerTextButton = new Button
        {
            Text = "View Player(s)"
        };

        viewPlayerTextButton.Clicked += async (s, args) =>
        {
            string playerTeamIdToView = playerIdTextField.Text;
            HttpClient httpClient = new HttpClient();
            string playerTeamsApiUrl = "http://localhost:5132/api/PlayerTeams";
            string playersApiUrl = "http://localhost:5132/api/Players"; 

            try
            {
                string apiUrl = playerTeamsApiUrl;
                bool singleResult = false;

                if (!string.IsNullOrWhiteSpace(playerTeamIdToView))
                {
                    if (!int.TryParse(playerTeamIdToView, out int convertedPlayerTeamId))
                    {
                        await DisplayAlert("Error", "Invalid PlayerTeam ID format", "OK");
                        return;
                    }
                    apiUrl += $"/{convertedPlayerTeamId}"; // Fetch specific PlayerTeam
                    singleResult = true;
                }

                // Send GET request to PlayerTeams API
                var response = await httpClient.GetAsync(apiUrl);
                if (!response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Error", "Failed to retrieve player-team data. Try again.", "OK");
                    return;
                }

                string responseBody = await response.Content.ReadAsStringAsync();
                List<PlayerTeamInfo> playerTeams;

                if (singleResult)
                {
                    // Deserialize a single object if a specific ID was requested
                    var singlePlayerTeam = JsonConvert.DeserializeObject<PlayerTeamInfo>(responseBody);
                    playerTeams = singlePlayerTeam != null ? new List<PlayerTeamInfo> { singlePlayerTeam } : new List<PlayerTeamInfo>();
                }
                else
                {
                    // Deserialize an array when fetching all PlayerTeams
                    playerTeams = JsonConvert.DeserializeObject<List<PlayerTeamInfo>>(responseBody);
                }

                if (playerTeams == null || playerTeams.Count == 0)
                {
                    await DisplayAlert("No Results", "No player-team associations found.", "OK");
                    return;
                }

                // Fetch player names for each PlayerTeam
                foreach (var pt in playerTeams)
                {
                    var playerResponse = await httpClient.GetAsync($"{playersApiUrl}/{pt.PlayerId}");
                    if (playerResponse.IsSuccessStatusCode)
                    {
                        string playerResponseBody = await playerResponse.Content.ReadAsStringAsync();
                        var player = JsonConvert.DeserializeObject<PlayerInfo>(playerResponseBody);
                        if (player != null)
                        {
                            pt.PlayerFirstName = player.FirstName;
                            pt.PlayerLastName = player.LastName;
                        }
                    }
                }

                // Format output
                string displayText = string.Join("\n", playerTeams.Select(pt =>
                    $"PlayerTeam ID: {pt.Id}, Player ID: {pt.PlayerId}, Team ID: {pt.TeamId}, Name: {pt.PlayerFirstName} {pt.PlayerLastName}"
                ));

                await DisplayAlert("Player-Team Info", displayText, "OK");
            }
            catch (HttpRequestException httpEx)
            {
                await DisplayAlert("Network Error", "Check API URL or network connection", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Exception: {ex.Message}", "OK");
            }
            finally
            {
                // Cleanup UI elements
                TeamManagerPageLayout.Children.Remove(playerIdTextField);
                TeamManagerPageLayout.Children.Remove(viewPlayerTextButton);
            }
        };

        TeamManagerPageLayout.Children.Add(playerIdTextField);
        TeamManagerPageLayout.Children.Add(viewPlayerTextButton);
    }

    class PlayerTeamInfo
    {
        public int Id { get; set; }        // PlayerTeam ID
        public int PlayerId { get; set; }
        public int TeamId { get; set; }
        public string PlayerFirstName { get; set; } = "Unknown";
        public string PlayerLastName { get; set; } = "Unknown";
    }

    class PlayerInfo
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }

    private void EditPlayerButton_Clicked(object sender, EventArgs e)
    {
        var playerIdTextField = new Entry
        {
            Placeholder = "Enter player id"
        };

        var playerTeamIdTextField = new Entry
        {
            Placeholder = "Enter playerTeam id"
        };

        var newTeamIdTextField = new Entry
        {
            Placeholder = "Enter new team id"
        };

        var newFirstNameTextField = new Entry
        {
            Placeholder = "Enter new first name"
        };

        var newLastNameTextField = new Entry
        {
            Placeholder = "Enter new last name"
        };

        var saveChangesButton = new Button
        {
            Text = "Save new player info"
        };

        saveChangesButton.Clicked += async (s, args) =>
        {
            string playerIdToEdit = playerIdTextField.Text;
            string playerTeamIdToEdit = playerTeamIdTextField.Text;
            string newTeamId = newTeamIdTextField.Text;
            string newFirstName = newFirstNameTextField.Text;
            string newLastName = newLastNameTextField.Text;

            if (string.IsNullOrWhiteSpace(newTeamId) ||
                string.IsNullOrWhiteSpace(playerIdToEdit) ||
                string.IsNullOrWhiteSpace(playerTeamIdToEdit) ||
                string.IsNullOrWhiteSpace(newFirstName) ||
                string.IsNullOrWhiteSpace(newLastName))
            {
                await DisplayAlert("Error", "No blank entries allowed, silly", "OK");
                return;
            }

            int convertedPlayerId = Convert.ToInt32(playerIdToEdit);
            int convertedPlayerTeamId = Convert.ToInt32(playerTeamIdToEdit);
            int convertedTeamId = Convert.ToInt32(newTeamId);

            HttpClient client = new HttpClient();

            try
            {
                string apiUrl = "http://localhost:5132"; // Replace with actual API URL

                // **Step 1: Update Player's First & Last Name**
                var playerUpdate = new
                {
                    Id = convertedPlayerId,
                    FirstName = newFirstName,
                    LastName = newLastName
                };

                string playerJson = JsonConvert.SerializeObject(playerUpdate);
                var playerContent = new StringContent(playerJson, Encoding.UTF8, "application/json");

                HttpResponseMessage playerResponse = await client.PutAsync($"{apiUrl}/api/Players/{convertedPlayerId}", playerContent);
                if (!playerResponse.IsSuccessStatusCode)
                {
                    await DisplayAlert("Error", "Failed to update player details.", "OK");
                    return;
                }

                // **Step 2: Update Player's Team ID**
                var playerTeamUpdate = new
                {
                    Id = convertedPlayerTeamId,
                    PlayerId = convertedPlayerId,
                    TeamId = convertedTeamId
                };

                string playerTeamJson = JsonConvert.SerializeObject(playerTeamUpdate);
                var playerTeamContent = new StringContent(playerTeamJson, Encoding.UTF8, "application/json");

                HttpResponseMessage playerTeamResponse = await client.PutAsync($"{apiUrl}/api/PlayerTeams/{convertedPlayerTeamId}", playerTeamContent);
                if (!playerTeamResponse.IsSuccessStatusCode)
                {
                    await DisplayAlert("Error", "Failed to update player's team.", "OK");
                    return;
                }

                await DisplayAlert("Success", $"Player ID '{convertedPlayerId}' updated successfully!", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Something went wrong. Are you sure you have connection?", "OK");
            }
            finally
            {
                TeamManagerPageLayout.Children.Remove(playerIdTextField);
                TeamManagerPageLayout.Children.Remove(playerTeamIdTextField);
                TeamManagerPageLayout.Children.Remove(newTeamIdTextField);
                TeamManagerPageLayout.Children.Remove(newFirstNameTextField);
                TeamManagerPageLayout.Children.Remove(newLastNameTextField);
                TeamManagerPageLayout.Children.Remove(saveChangesButton);
            }
        };

        TeamManagerPageLayout.Children.Add(playerIdTextField);
        TeamManagerPageLayout.Children.Add(playerTeamIdTextField);
        TeamManagerPageLayout.Children.Add(newTeamIdTextField);
        TeamManagerPageLayout.Children.Add(newFirstNameTextField);
        TeamManagerPageLayout.Children.Add(newLastNameTextField);
        TeamManagerPageLayout.Children.Add(saveChangesButton);
    }

    private void DeletePlayerButton_Clicked(object sender, EventArgs e)
    {
        var playerTeamIdTextField = new Entry
        {
            Placeholder = "Enter PlayerTeam id to be deleted"
        };

        var deletePlayerButton = new Button
        {
            Text = "DELETE FOREVER (a long time)"
        };

        deletePlayerButton.Clicked += async (s, args) =>
        {
            string playerTeamIdToDelete = playerTeamIdTextField.Text;

            if (string.IsNullOrWhiteSpace(playerTeamIdToDelete))
            {
                await DisplayAlert("Error", "PlayerTeam id can't be empty, silly", "OK");
                return;
            }

            int convertedPlayerTeamId = Convert.ToInt32(playerTeamIdToDelete);
            HttpClient client = new HttpClient();

            try
            {
                string apiUrl = "http://localhost:5132";

                // Get Player ID from PlayerTeam
                HttpResponseMessage getPlayerTeamResponse = await client.GetAsync($"{apiUrl}/api/PlayerTeams/{convertedPlayerTeamId}");

                if (!getPlayerTeamResponse.IsSuccessStatusCode)
                {
                    await DisplayAlert("Error", "Failed to retrieve PlayerTeam details.", "OK");
                    return;
                }

                string responseContent = await getPlayerTeamResponse.Content.ReadAsStringAsync();
                var playerTeam = JsonConvert.DeserializeObject<PlayerTeam>(responseContent);

                if (playerTeam == null)
                {
                    await DisplayAlert("Error", "Invalid PlayerTeam data received.", "OK");
                    return;
                }

                int playerId = playerTeam.PlayerId;

                // Delete PlayerTeam entry
                HttpResponseMessage deletePlayerTeamResponse = await client.DeleteAsync($"{apiUrl}/api/PlayerTeams/{convertedPlayerTeamId}");

                if (!deletePlayerTeamResponse.IsSuccessStatusCode)
                {
                    await DisplayAlert("Error", "Failed to delete PlayerTeam entry.", "OK");
                    return;
                }

                // Delete Player entry
                HttpResponseMessage deletePlayerResponse = await client.DeleteAsync($"{apiUrl}/api/Players/{playerId}");

                if (!deletePlayerResponse.IsSuccessStatusCode)
                {
                    await DisplayAlert("Error", "Failed to delete Player.", "OK");
                    return;
                }

                await DisplayAlert("Success", $"Player ID '{playerId}' and associated team entry have been deleted!", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Something went wrong. I'm running out of internet related jokes.", "OK");
            }
            finally
            {
                TeamManagerPageLayout.Children.Remove(playerTeamIdTextField);
                TeamManagerPageLayout.Children.Remove(deletePlayerButton);
            }
        };

        TeamManagerPageLayout.Children.Add(playerTeamIdTextField);
        TeamManagerPageLayout.Children.Add(deletePlayerButton);
    }

}