using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;

namespace Grandivydashboard.Components.Pages
{
    public partial class EditGameTable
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
            gameTable = await lotoService.GetGameTableById(Id);

            subRoomsForSubRoomId = await lotoService.GetSubRooms();
        }
        protected bool errorVisible;
        protected Grandivydashboard.Models.App.GameTable gameTable;

        protected IEnumerable<Grandivydashboard.Models.App.SubRoom> subRoomsForSubRoomId;

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task FormSubmit()
        {
            try
            {
                await lotoService.UpdateGameTable(Id, gameTable);
                // DialogService.Close(gameTable);
                NavigationManager.NavigateTo("game-tables");
            }
            catch (Exception ex)
            {
                errorVisible = true;
            }
        }

        protected async Task CancelButtonClick(MouseEventArgs args)
        {
            // DialogService.Close(null);
            NavigationManager.NavigateTo("game-tables");
        }
    }
}