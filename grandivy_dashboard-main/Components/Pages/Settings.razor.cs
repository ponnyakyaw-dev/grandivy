using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;

namespace Grandivydashboard.Components.Pages
{
    public partial class Settings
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

        protected IEnumerable<Grandivydashboard.Models.App.Setting> settings;

        protected RadzenDataGrid<Grandivydashboard.Models.App.Setting> grid0;

        [Inject]
        protected SecurityService Security { get; set; }
        protected override async Task OnInitializedAsync()
        {
            settings = await lotoService.GetSettings();
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            // await DialogService.OpenAsync<AddSetting>("Add Setting", null);
            // await grid0.Reload();
            NavigationManager.NavigateTo("/add-setting");

        }

        protected async Task EditRow(Grandivydashboard.Models.App.Setting args)
        {
            // await DialogService.OpenAsync<EditSetting>("Edit Setting", new Dictionary<string, object> { { "Id", args.Id } });
            NavigationManager.NavigateTo($"edit-setting/{args.Id}");
        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Setting setting)
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")) ||
                Security.User.Roles.Any(role => role.Name.Contains("P1")))
            {
                NotificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not allowed to perform this action.");
                return;
            }

            try
            {
                if (await DialogService.Confirm("Are you sure you want to delete this record?") == true)
                {
                    var deleteResult = await lotoService.DeleteSetting(setting.Id);

                    if (deleteResult != null)
                    {
                        await grid0.Reload();
                    }
                }
            }
            catch (Exception ex)
            {
                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Error,
                    Summary = $"Error",
                    Detail = $"Unable to delete Setting"
                });
            }
        }
    }
}