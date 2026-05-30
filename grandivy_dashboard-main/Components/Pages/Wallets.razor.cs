using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;

namespace Grandivydashboard.Components.Pages
{
    public partial class Wallets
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

        protected IEnumerable<Grandivydashboard.Models.App.Wallet> wallets;

        protected RadzenDataGrid<Grandivydashboard.Models.App.Wallet> grid0;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        protected async Task Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            await grid0.GoToPage(0);

            var query = new Query
            {
                Filter = $@"i => i.Player.Wallet.WalletAddress.Contains(@0) || i.Player.Username.Contains(@0)",
                FilterParameters = new object[] { search },
                Expand = "Player",
                OrderBy = "CreatedAt desc"
            };

            // If LoggedIn user is not Admin, allow to see Players related
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")))
            {
                query.Filter += $@" && i.Player.PlayerInvitationCode.AgentId == @2";
                query.FilterParameters = new object[] { search, Guid.Parse(Security.User.Id) };
            }

            wallets = await lotoService.GetWallets(query);
        }
        protected override async Task OnInitializedAsync()
        {
            var query1 = new Query
            {
                Expand = "Player",
                OrderBy = "CreatedAt desc"
            };

            wallets = await lotoService.GetWallets(query1);
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            NavigationManager.NavigateTo("add-wallet");
        }

        protected async Task EditRow(Grandivydashboard.Models.App.Wallet args)
        {
            NavigationManager.NavigateTo($"edit-wallet/{args.Id}");
        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Wallet wallet)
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
                    var deleteResult = await lotoService.DeleteWallet(wallet.Id);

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
                    Detail = $"Unable to delete Wallet"
                });
            }
        }

        protected async Task ViewTransactions(MouseEventArgs args, Grandivydashboard.Models.App.Wallet wallet)
        {
            NavigationManager.NavigateTo($"transaction/{wallet.Id}/wallet");
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await lotoService.ExportWalletsToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Player",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Wallets");
            }

            if (args == null || args.Value == "xlsx")
            {
                await lotoService.ExportWalletsToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Player",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Wallets");
            }
        }
    }
}