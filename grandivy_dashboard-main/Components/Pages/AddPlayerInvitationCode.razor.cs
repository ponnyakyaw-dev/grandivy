using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;

namespace Grandivydashboard.Components.Pages
{
    public partial class AddPlayerInvitationCode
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

        [Inject]
        public SecurityService SecurityService { get; set; }

        protected IEnumerable<Grandivydashboard.Models.ApplicationUser> users;

        protected override async Task OnInitializedAsync()
        {
            playerInvitationCode = new Grandivydashboard.Models.App.PlayerInvitationCode();
        }
        protected bool errorVisible;
        protected Grandivydashboard.Models.App.PlayerInvitationCode playerInvitationCode;

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task FormSubmit()
        {
            try
            {
                playerInvitationCode.CreatedAt = DateTime.UtcNow;
                playerInvitationCode.AgentId = Guid.Parse(Security.User.Id);
                await lotoService.CreatePlayerInvitationCode(playerInvitationCode);
                NavigationManager.NavigateTo("player-invitation-codes");
            }
            catch (Exception ex)
            {
                errorVisible = true;
            }
        }

        protected async Task CancelButtonClick(MouseEventArgs args)
        {
            // DialogService.Close(null);
            NavigationManager.NavigateTo("player-invitation-codes");
        }
    }
}
