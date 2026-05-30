using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;

namespace Grandivydashboard.Components.Pages
{
    public partial class Announcements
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

        protected IEnumerable<Grandivydashboard.Models.App.Announcement> announcements;

        protected RadzenDataGrid<Grandivydashboard.Models.App.Announcement> grid0;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            await grid0.GoToPage(0);

            announcements = await lotoService.GetAnnouncements(new Query { Filter = $@"i => i.Title.Contains(@0) || i.Message.Contains(@0)", FilterParameters = new object[] { search } });
        }
        protected override async Task OnInitializedAsync()
        {
            announcements = await lotoService.GetAnnouncements(new Query { Filter = $@"i => i.Title.Contains(@0) || i.Message.Contains(@0)", FilterParameters = new object[] { search } });
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            // await DialogService.OpenAsync<AddAnnouncement>("Add Announcement", null);
            // await grid0.Reload();
            NavigationManager.NavigateTo("add-announcement");
        }

        protected async Task EditRow(Grandivydashboard.Models.App.Announcement args)
        {
            // await DialogService.OpenAsync<EditAnnouncement>("Edit Announcement", new Dictionary<string, object> { { "Id", args.Id } });
            // NavigationManager.NavigateTo($"edit-announcement/{args.Id}");
        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Announcement announcement)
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
                    var deleteResult = await lotoService.DeleteAnnouncement(announcement.Id);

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
                    Detail = $"Unable to delete Announcement"
                });
            }
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await lotoService.ExportAnnouncementsToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Announcements");
            }

            if (args == null || args.Value == "xlsx")
            {
                await lotoService.ExportAnnouncementsToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Announcements");
            }
        }
    }
}