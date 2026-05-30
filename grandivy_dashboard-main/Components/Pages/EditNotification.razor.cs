using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;

namespace Grandivydashboard.Components.Pages
{
    public partial class EditNotification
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
            notification = await lotoService.GetNotificationById(Id);

            playersForPlayerId = await lotoService.GetPlayers();

            await lotoService.UpdateNotificationIsViewed(Id);
        }
        protected bool errorVisible;
        protected Grandivydashboard.Models.App.Notification notification;

        protected IEnumerable<Grandivydashboard.Models.App.Player> playersForPlayerId;

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task FormSubmit()
        {
            try
            {
                // await lotoService.UpdateNotification(Id, notification);
                // DialogService.Close(notification);
                // NavigationManager.NavigateTo("notifications");
            }
            catch (Exception ex)
            {
                errorVisible = true;
            }
        }

        protected async Task CancelButtonClick(MouseEventArgs args)
        {
            DialogService.Close(null);
            // NavigationManager.NavigateTo("notifications");
        }
    }
}