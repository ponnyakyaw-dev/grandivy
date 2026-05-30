using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;
using Grandivydashboard.Models.App;

namespace Grandivydashboard.Components.Pages
{
    public partial class BetView
    {
        [Inject]
        protected IJSRuntime JSRuntime { get; set; }

        [Inject]
        protected NavigationManager NavigationManager { get; set; }

        [Inject]
        protected DialogService DialogService { get; set; }

        [Inject]
        protected TooltipService TooltipService { get; set; }

        [Inject]
        protected ContextMenuService ContextMenuService { get; set; }

        [Inject]
        protected NotificationService NotificationService { get; set; }

        [Inject]
        public AppDbService lotoService { get; set; }

        protected IEnumerable<Grandivydashboard.Models.App.BetViewViewModel> betViews;

        protected RadzenDataGrid<Grandivydashboard.Models.App.BetViewViewModel> grid0;

        [Inject]
        protected SecurityService Security { get; set; }

        [Parameter]
        public bool ShowClose { get; set; } = true;

        [Parameter]
        public Bet Bet { get; set; }

        [Parameter]
        public Player Player { get; set; }

        protected override async Task OnInitializedAsync()
        {
            betViews = await lotoService.GetBetViewsByBetId(Bet.Id);
        }

        string GetRelativeTime(DateTime time)
        {
            var span = DateTime.UtcNow - time;
            if (span.TotalDays >= 1)
            {
                int days = (int)span.TotalDays;
                return days == 1 ? "1 day ago" : $"{days} days ago";
            }
            else if (span.TotalHours >= 1)
            {
                int hours = (int)span.TotalHours;
                return hours == 1 ? "1 hour ago" : $"{hours} hours ago";
            }
            else if (span.TotalMinutes >= 1)
            {
                int minutes = (int)span.TotalMinutes;
                return minutes == 1 ? "1 minute ago" : $"{minutes} minutes ago";
            }
            else
            {
                return "Just now";
            }
        }
    }
}