using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;

namespace Grandivydashboard.Components.Pages
{
    public partial class AddWallet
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

        protected override async Task OnInitializedAsync()
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")) ||
                           Security.User.Roles.Any(role => role.Name.Contains("P1")))
            {
                NavigationManager.NavigateTo("not-authorized", true);
                return;
            }
            wallet = new Grandivydashboard.Models.App.Wallet();

            playersForPlayerId = await lotoService.GetPlayers();
        }
        protected bool errorVisible;
        protected Grandivydashboard.Models.App.Wallet wallet;

        protected IEnumerable<Grandivydashboard.Models.App.Player> playersForPlayerId;

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task FormSubmit()
        {
            try
            {
                wallet.CreatedAt = DateTime.UtcNow;
                await lotoService.CreateWallet(wallet);
                NavigationManager.NavigateTo($"wallets");
            }
            catch (Exception ex)
            {
                errorVisible = true;
            }
        }

        protected async Task CancelButtonClick(MouseEventArgs args)
        {
            // DialogService.Close(null);
            NavigationManager.NavigateTo($"wallets");
        }
    }
}