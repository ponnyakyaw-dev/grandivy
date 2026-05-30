using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;

namespace Grandivydashboard.Components.Pages
{
    public partial class GameTables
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

        protected IEnumerable<Grandivydashboard.Models.App.GameTable> gameTables;

        protected RadzenDataGrid<Grandivydashboard.Models.App.GameTable> grid0;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            await grid0.GoToPage(0);

            gameTables = await lotoService.GetGameTables(new Query
            {
                Filter = $@"i => i.SubRoom.Room.Name.Contains(@0) || i.SubRoom.Name.Contains(@0) || i.FirstLayoutName.Contains(@0)",
                FilterParameters = new object[] { search },
                Expand = "SubRoom,SubRoom.Room"
            });
        }
        protected override async Task OnInitializedAsync()
        {
            gameTables = await lotoService.GetGameTables(new Query
            {
                // Filter = $@"SubRoom.Room.Name.Contains(@0) || SubRoom.Name.Contains(@0) || FirstLayoutName.Contains(@0) || WinableSituation.Contains(@0)",
                // FilterParameters = new object[] { search },
                Expand = "SubRoom,SubRoom.Room"
            });
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            // await DialogService.OpenAsync<AddGameTable>("Add GameTable", null);
            // await grid0.Reload();
            NavigationManager.NavigateTo("add-game-table");
        }

        protected async Task EditRow(Grandivydashboard.Models.App.GameTable args)
        {
            // await DialogService.OpenAsync<EditGameTable>("Edit GameTable", new Dictionary<string, object> { {"Id", args.Id} });
            NavigationManager.NavigateTo($"edit-game-table/{args.Id}");
        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.GameTable gameTable)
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
                    var deleteResult = await lotoService.DeleteGameTable(gameTable.Id);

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
                    Detail = $"Unable to delete GameTable"
                });
            }
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await lotoService.ExportGameTablesToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "SubRoom",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "GameTables");
            }

            if (args == null || args.Value == "xlsx")
            {
                await lotoService.ExportGameTablesToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "SubRoom",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "GameTables");
            }
        }
    }
}