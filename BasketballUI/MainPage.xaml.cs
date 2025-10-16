using BasketballUI.Models;
// using Microsoft.UI.Xaml.Controls;        returns error but I commented it out just in case it's needed later
// Notes: Under the project properties -> build -> general, I changed the platform target to Any CPU as it didn't work for me before
// If that change breaks yours for some reason, change it back to x64 or whatever you had
// I copied all model classes except GameOfBasketballContext due to errors
using Newtonsoft.Json;
using System.Diagnostics;
using System.Threading.Tasks;

namespace BasketballUI
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            
            CounterBtn.Text = $"Click the tabs to Git started!";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        /* async private Task<List<Team>> GetTeamAsync()
        {
            string apiUrl = "http://localhost:5132/WeatherForecast";
            List<Team> peopleTeam = null;

            using (HttpClient client = new HttpClient()) {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();
                        peopleTeam = JsonConvert.DeserializeObject<List<Team>>(jsonString);

                    }
                    else
                    {
                        return null;
                        Debug.WriteLine("API request failed with status code: " + response.StatusCode);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error: " + ex.Message);
                    return null;
                }
            }
            return peopleTeam;
        }

        async private void GetDataBtn_Clicked(object sender, EventArgs e)
        {
            Debug.WriteLine("GetDataBtn_Clicked");
            var theTeam = await GetTeamAsync();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                // teamListView.ItemsSource = theTeam;  (needs to be implemented in a similar manner as the chart in Bilitski's 3rd vid)
            });
        } */
    }

}
