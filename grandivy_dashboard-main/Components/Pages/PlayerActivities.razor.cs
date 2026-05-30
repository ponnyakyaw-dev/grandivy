using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;

namespace Grandivydashboard.Components.Pages
{
    public partial class PlayerActivities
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

        protected IEnumerable<Grandivydashboard.Models.App.PlayerActivity> playerActivities;

        protected RadzenDataGrid<Grandivydashboard.Models.App.PlayerActivity> grid0;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            await grid0.GoToPage(0);

            var query = new Query
            {
                Filter = $@"b => (b.Player.Username.Contains(@0) || b.LoginIP.Contains(@0))",
                FilterParameters = new object[] { search },
                Expand = "Player",
                OrderBy = "LastLoginTime desc"

            };

            // If LoggedIn user is not Admin, allow to see Players related
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")))
            {
                query.Filter += $@" && b => b.Player.PlayerInvitationCode.AgentId == @1";
                query.FilterParameters = new object[] { search, Guid.Parse(Security.User.Id) };
            }

            playerActivities = await lotoService.GetPlayerActivities(query);

        }
        protected override async Task OnInitializedAsync()
        {
            var query1 = new Query
            {
                Expand = "Player",
                OrderBy = "LastLoginTime desc",
            };
            var query = new Query
            {
                Filter = $@"b => b.Player.PlayerInvitationCode.AgentId == @0",
                FilterParameters = new object[] { Guid.Parse(Security.User.Id) },
                Expand = "Player",
                OrderBy = "LastLoginTime desc"

            };
            playerActivities = Security.User.Roles.Where(o => o.Name.Contains("P2")).Any() ? await lotoService.GetPlayerActivities(query) : await lotoService.GetPlayerActivities(query1);

            // playerActivities = Security.User.Roles.Where(o => o.Name.Contains("P2")).Any() ?
            //                     await lotoService.GetPlayerActivities(query) :
            //                     await lotoService.GetPlayerActivities();
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            // await DialogService.OpenAsync<AddPlayerActivity>("Add PlayerActivity", null);
            // await grid0.Reload();
            // NavigationManager.NavigateTo("add-player-activity");
        }

        protected async Task EditRow(Grandivydashboard.Models.App.PlayerActivity args)
        {
            // await DialogService.OpenAsync<EditPlayerActivity>("Edit PlayerActivity", new Dictionary<string, object> { {"Id", args.Id} });
            // NavigationManager.NavigateTo($"edit-player-activity/{args.Id}");
        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.PlayerActivity playerActivity)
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
                    var deleteResult = await lotoService.DeletePlayerActivity(playerActivity.Id);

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
                    Detail = $"Unable to delete PlayerActivity"
                });
            }
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await lotoService.ExportPlayerActivitiesToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Player",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "PlayerActivities");
            }

            if (args == null || args.Value == "xlsx")
            {
                await lotoService.ExportPlayerActivitiesToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Player",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "PlayerActivities");
            }
        }
    }
}