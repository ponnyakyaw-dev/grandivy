using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;

namespace Grandivydashboard.Components.Pages
{
    public partial class PlayerInvitationCodes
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

        protected IEnumerable<Grandivydashboard.Models.App.PlayerInvitationCode> playerInvitationCodes;

        protected RadzenDataGrid<Grandivydashboard.Models.App.PlayerInvitationCode> grid0;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            await grid0.GoToPage(0);

            var query = new Query
            {
                Filter = $@"i => i.InvitationCode.Contains(@0)",
                FilterParameters = new object[] { search }
            };

            // If LoggedIn user is not Admin, allow to see Players related
            if (!Security.User.Roles.Where(o => o.Name.Contains("P2")).Any())
            {
                query.Filter += $@" && b.AgentId == @1";
                query.FilterParameters = new object[] { search, Guid.Parse(Security.User.Id) };
            }

            playerInvitationCodes = await lotoService.GetPlayerInvitationCodes(query);
        }
        protected override async Task OnInitializedAsync()
        {
            var query = new Query
            {
                Filter = $@"b => b.AgentId == @0",
                FilterParameters = new object[] { Guid.Parse(Security.User.Id) }
            };

            playerInvitationCodes = Security.User.Roles.Where(o => o.Name.Contains("P2")).Any() ?
                                await lotoService.GetPlayerInvitationCodes(query) :
                                await lotoService.GetPlayerInvitationCodes();
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            // await DialogService.OpenAsync<AddPlayerInvitationCode>("Add PlayerInvitationCode", null);
            // await grid0.Reload();
            NavigationManager.NavigateTo("add-player-invitation-code");
        }

        // protected async Task EditRow(Grandivydashboard.Models.App.PlayerInvitationCode args)
        // {
        //     // await DialogService.OpenAsync<EditPlayerInvitationCode>("Edit PlayerInvitationCode", new Dictionary<string, object> { {"Id", args.Id} });
        //     NavigationManager.NavigateTo($"edit-player-invitation-code/{args.Id}");
        // }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.PlayerInvitationCode playerInvitationCode)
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
                    var deleteResult = await lotoService.DeletePlayerInvitationCode(playerInvitationCode.Id);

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
                    Detail = $"Unable to delete PlayerInvitationCode"
                });
            }
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await lotoService.ExportPlayerInvitationCodesToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "PlayerInvitationCodes");
            }

            if (args == null || args.Value == "xlsx")
            {
                await lotoService.ExportPlayerInvitationCodesToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "PlayerInvitationCodes");
            }
        }
    }
}