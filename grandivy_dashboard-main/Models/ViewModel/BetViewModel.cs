// The ViewModel class that wraps your EF Core model
public class BetViewModel
{
    public Grandivydashboard.Models.App.Bet Bet { get; set; }
    public string SelectedGameName { get; set; }
    // Any other UI-specific properties can go here
}