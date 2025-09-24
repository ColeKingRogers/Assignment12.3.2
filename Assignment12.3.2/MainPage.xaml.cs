using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;



namespace Assignment12._3._2
{
    public partial class MainPage : ContentPage
    {
        private readonly Data.LeaderboardDataContext context;
        public ObservableCollection<Models.Leaderboard> Leaderboards { get; set; }
        public MainPage(Data.LeaderboardDataContext _context)
        {
            InitializeComponent();
            context = _context;
            Leaderboards = new ObservableCollection<Models.Leaderboard>();
            BindingContext = this;
            LoadLeaderboards();

        }
        public async void LoadLeaderboards()
        {
            try
            {
                await context.Database.EnsureCreatedAsync();
                SortLeaderboardByScore();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred while loading users: {ex.Message}", "OK");
            }
        }
        public async void OnAddScoreClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text) || ScoreEntry.Text == null || !int.TryParse(ScoreEntry.Text, out int score))
            {
                await DisplayAlert("Validation Error", "Name cannot be empty and Score must be a valid number.", "OK");
                return;
            }
            try
            {
                var newUser = new Models.Leaderboard
                {
                    PlayerName = NameEntry.Text,
                    Score = Convert.ToInt32(ScoreEntry.Text)
                };

                context.Leaderboards.Add(newUser);
                await context.SaveChangesAsync();
                Leaderboards.Add(newUser);
                NameEntry.Text = string.Empty;
                ScoreEntry.Text = string.Empty;
                SortLeaderboardByScore();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred while adding the score: {ex.Message}", "OK");
            }
        }
        public async void OnDeleteScoreClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Models.Leaderboard user)
            {
                bool confirm = await DisplayAlert("Confirm Delete", $"Are you sure you want to delete {user.PlayerName}?", "Yes", "No");
                if (confirm)
                {
                    try
                    {
                        context.Leaderboards.Remove(user);
                        await context.SaveChangesAsync();
                        Leaderboards.Remove(user);
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", $"An error occurred while deleting the user: {ex.Message}", "OK");
                    }
                }
            }
        }
        public async void OnEditScoreClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Models.Leaderboard user)
            {
                string newName = await DisplayPromptAsync("Edit User", "Enter new name:", initialValue: user.PlayerName);
                if (string.IsNullOrWhiteSpace(newName))
                {
                    await DisplayAlert("Validation Error", "Name cannot be empty.", "OK");
                    return;
                }
                string newEmail = await DisplayPromptAsync("Edit User", "Enter new email:", initialValue: Convert.ToString(user.Score));
                try
                {
                    user.PlayerName = newName;
                    user.Score = Convert.ToInt32(newEmail);
                    context.Leaderboards.Update(user);
                    await context.SaveChangesAsync();
                    var index = Leaderboards.IndexOf(user);
                    if (index >= 0)
                    {
                        Leaderboards[index] = user;
                    }
                    SortLeaderboardByScore();
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", $"An error occurred while updating the user: {ex.Message}", "OK");
                }
            }
        }
        public async void SortLeaderboardByScore()
        {
            try
            {
                var sortedUsers = await context.Leaderboards.OrderByDescending(u => u.Score).ToListAsync();
                Leaderboards.Clear();
                foreach (var user in sortedUsers)
                {
                    Leaderboards.Add(user);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred while sorting users: {ex.Message}", "OK");
            }
        }
    }
}
