using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using BasketballUI.Models;
using Microsoft.Maui.Controls;

namespace BasketballUI
{
    public partial class StatsViewingPage : ContentPage
    {
        private readonly HttpClient _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5132") };

        public StatsViewingPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TeamIdEntry.Text) || !int.TryParse(TeamIdEntry.Text, out int teamId))
            {
                await DisplayAlert("Error", "Please enter a valid Team ID.", "OK");
                return;
            }

            await PopulateGrid(teamId);
        }

        private async Task PopulateGrid(int teamId)
        {
            StatsGrid.Children.Clear(); // Clear previous data if any

            // Fetch stats from API
            List<SeasonStat> allPlayerStats = await _httpClient.GetFromJsonAsync<List<SeasonStat>>("api/SeasonStats");

            if (allPlayerStats == null || !allPlayerStats.Any())
            {
                await DisplayAlert("Error", "No stats available.", "OK");
                return;
            }

            // Filter for players on the specified team
            var teamPlayerStats = allPlayerStats.Where(p => p.Id == teamId).ToList();
            if (!teamPlayerStats.Any())
            {
                await DisplayAlert("Error", "No players found for this team.", "OK");
                return;
            }

            // Compute team totals
            var teamTotals = new SeasonStat
            {
                FirstName = "Team",
                LastName = "",
                Total2PtsMade = teamPlayerStats.Sum(p => p.Total2PtsMade ?? 0),
                Total2PtsMissed = teamPlayerStats.Sum(p => p.Total2PtsMissed ?? 0),
                Total3PtsMade = teamPlayerStats.Sum(p => p.Total3PtsMade ?? 0),
                Total3PtsMissed = teamPlayerStats.Sum(p => p.Total3PtsMissed ?? 0),
                TotalFtmade = teamPlayerStats.Sum(p => p.TotalFtmade ?? 0),
                TotalFtmissed = teamPlayerStats.Sum(p => p.TotalFtmissed ?? 0),
                TotalAssists = teamPlayerStats.Sum(p => p.TotalAssists ?? 0),
                TotalBlocks = teamPlayerStats.Sum(p => p.TotalBlocks ?? 0),
                TotalSteals = teamPlayerStats.Sum(p => p.TotalSteals ?? 0),
                TotalFouls = teamPlayerStats.Sum(p => p.TotalFouls ?? 0),
                TotalTurnovers = teamPlayerStats.Sum(p => p.TotalTurnovers ?? 0),
                TotalOreb = teamPlayerStats.Sum(p => p.TotalOreb ?? 0),
                TotalDreb = teamPlayerStats.Sum(p => p.TotalDreb ?? 0),
            };

            // Column Headers
            string[] headers = { "Member", "Pts", "Fouls", "2pt FG", "3pt FG", "FT", "Steal", "Turnover", "Block", "Assist", "O. Rebound", "D. Rebound" };
            for (int col = 0; col < headers.Length; col++)
            {
                StatsGrid.Add(new Label
                {
                    Text = headers[col],
                    FontAttributes = FontAttributes.Bold,
                    HorizontalOptions = LayoutOptions.Center,
                    Margin = new Thickness(5)
                }, col, 0);
            }

            // Populate team stats
            AddStatRow(1, teamTotals);

            // Populate player stats
            int row = 2;
            foreach (var player in teamPlayerStats)
            {
                AddStatRow(row++, player);
            }

            StatsGrid.IsVisible = true;
        }

        private void AddStatRow(int row, SeasonStat stats)
        {
            string[] values =
            {
                stats.FirstName + " " + stats.LastName,
                ((stats.Total2PtsMade ?? 0) * 2 + (stats.Total3PtsMade ?? 0) * 3 + (stats.TotalFtmade ?? 0)).ToString(),
                (stats.TotalFouls ?? 0).ToString(),
                (stats.Total2PtsMade ?? 0).ToString(),
                (stats.Total3PtsMade ?? 0).ToString(),
                (stats.TotalFtmade ?? 0).ToString(),
                (stats.TotalSteals ?? 0).ToString(),
                (stats.TotalTurnovers ?? 0).ToString(),
                (stats.TotalBlocks ?? 0).ToString(),
                (stats.TotalAssists ?? 0).ToString(),
                (stats.TotalOreb ?? 0).ToString(),
                (stats.TotalDreb ?? 0).ToString()
            };

            for (int col = 0; col < values.Length; col++)
            {
                StatsGrid.Add(new Label
                {
                    Text = values[col],
                    HorizontalOptions = LayoutOptions.Center,
                    Margin = new Thickness(5),
                    Padding = new Thickness(10, 5)
                }, col, row);
            }
        }
    }
}
