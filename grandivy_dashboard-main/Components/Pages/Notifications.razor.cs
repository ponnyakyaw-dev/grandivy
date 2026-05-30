using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;

namespace Grandivydashboard.Components.Pages
{
    public partial class Notifications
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

        protected IEnumerable<Grandivydashboard.Models.App.Notification> notifications;

        protected RadzenDataGrid<Grandivydashboard.Models.App.Notification> grid0;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            await grid0.GoToPage(0);

            var query = new Query
            {
                Filter = $@"b => b.Player.Username.Contains(@0) || b.Message.Contains(@0)",
                FilterParameters = new object[] { search },
                Expand = "Player"
            };

            // If LoggedIn user is not Admin, allow to see Players related
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")))
            {
                query.Filter += $@" && b => b.Player.PlayerInvitationCode.AgentId == @1";
                query.FilterParameters = new object[] { search, Guid.Parse(Security.User.Id) };
            }

            // Get filtered bets using the query
            notifications = await lotoService.GetNotifications(query);
        }
        protected override async Task OnInitializedAsync()
        {
            var query1 = new Query
            {
                Expand = "Player"
            };

            // If LoggedIn user is not Admin, allow to see Players related
            var query2 = new Query
            {
                Filter = $@"b => b.Player.PlayerInvitationCode.AgentId == @0",
                FilterParameters = new object[] { Guid.Parse(Security.User.Id) },
                Expand = "Player"
            };

            notifications = Security.User.Roles.Where(o => o.Name.Contains("P2")).Any() ?
                                await lotoService.GetNotifications(query2) :
                                await lotoService.GetNotifications(query1);
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            // await DialogService.OpenAsync<AddNotification>("Add Notification", null);
            // await grid0.Reload();
            // NavigationManager.NavigateTo("add-notification");
        }

        protected async Task EditRow(Grandivydashboard.Models.App.Notification args)
        {
            await DialogService.OpenAsync<EditNotification>("Notification Detail", new Dictionary<string, object> { { "Id", args.Id } });
            await grid0.Reload();
            // NavigationManager.NavigateTo($"edit-notification/{args.Id}");
        }

        void CellRender(RowRenderEventArgs<Grandivydashboard.Models.App.Notification> args)
        {
            if (!args.Data.IsViewed)
            {
                args.Attributes.Add("style", "background-color: lightgrey;");
            }
        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Notification notification)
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
                    var deleteResult = await lotoService.DeleteNotification(notification.Id);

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
                    Detail = $"Unable to delete Notification"
                });
            }
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await lotoService.ExportNotificationsToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Player",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Notifications");
            }

            if (args == null || args.Value == "xlsx")
            {
                await lotoService.ExportNotificationsToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Player",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Notifications");
            }
        }
    }
}