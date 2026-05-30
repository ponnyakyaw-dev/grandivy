using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;

namespace Grandivydashboard.Components.Pages
{
    public partial class EditPlayer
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

        [Parameter]
        public Guid Id { get; set; }

        protected override async Task OnInitializedAsync()
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")) ||
               Security.User.Roles.Any(role => role.Name.Contains("P1")))
            {
                NavigationManager.NavigateTo("not-authorized", true);
                return;
            }

            player = await lotoService.GetPlayerById(Id);

            playerInvitationCodesForInvitationId = await lotoService.GetPlayerInvitationCodes();
        }
        protected bool errorVisible;
        protected Grandivydashboard.Models.App.Player player;

        protected IEnumerable<Grandivydashboard.Models.App.PlayerInvitationCode> playerInvitationCodesForInvitationId;

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task FormSubmit()
        {
            try
            {
                await lotoService.UpdatePlayer(Id, player);
                // DialogService.Close(player);
                NavigationManager.NavigateTo("players");
            }
            catch (Exception ex)
            {
                errorVisible = true;
            }
        }

        protected async Task CancelButtonClick(MouseEventArgs args)
        {
            // DialogService.Close(null);
            NavigationManager.NavigateTo("players");
        }
    }
}