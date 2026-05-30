using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;
using Grandivydashboard.Models.App;

namespace Grandivydashboard.Components.Pages
{
    public partial class Transactions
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

        protected IEnumerable<Grandivydashboard.Models.App.Transaction> transactions;

        protected RadzenDataGrid<Grandivydashboard.Models.App.Transaction> grid0;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        [Parameter]
        public Guid RelatedId { get; set; }

        [Parameter]
        public string Record { get; set; }

        protected async Task Search(ChangeEventArgs args)
        {
            search = args.Value?.ToString() ?? string.Empty;

            // Guid.TryParse(search, out var searchGuid);
            var query = new Query
            {
                Filter = "i => i.Player.Username.Contains(@0) || i.PaymentMethod.Contains(@0)",
                FilterParameters = new object[] { search },
                Expand = "Player",
                OrderBy = "UpdatedAt desc"
            };

            // If LoggedIn user is not Admin, allow to see Players related
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")))
            {
                query.Filter += $@" && b.Player.PlayerInvitationCode.AgentId == @1";
                query.FilterParameters = new object[] { search, Guid.Parse(Security.User.Id) };
            }

            transactions = await lotoService.GetTransactions(query);

            await grid0.GoToPage(0);
        }

        protected override async Task OnInitializedAsync()
        {
            var query1 = new Query
            {
                Filter = "b => b.TransactionType !=@0 && b.TransactionType !=@1",
                FilterParameters = new object[] { (int)TransactionType.Bonus, (int)TransactionType.Bet },
                Expand = "Player",
                OrderBy = "UpdatedAt desc"
            };

            transactions = await lotoService.GetTransactions(query1);
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            NavigationManager.NavigateTo("add-transaction");
        }

        protected async Task EditRow(Grandivydashboard.Models.App.Transaction args)
        {

        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Transaction transaction)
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
                    var deleteResult = await lotoService.DeleteTransaction(transaction.Id);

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
                    Detail = $"Unable to delete Transaction"
                });
            }
        }

        protected async Task ImageClick(MouseEventArgs args, Grandivydashboard.Models.App.Transaction transaction)
        {
            await DialogService.OpenAsync<ImageView>("Evidence",
                new Dictionary<string, object> { { "Id", transaction.Id } },
                new DialogOptions()
                {
                    Resizable = true,
                    Draggable = true,
                });
        }

        protected async Task GridDepositButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Transaction transaction)
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")))
            {
                NotificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not allowed to perform this action.");
                return;
            }

            try
            {
                if (await DialogService.Confirm("Are you sure you want to allow deposit?") == true)
                {
                    transaction.Status = TransactionStatus.Success;
                    await lotoService.ProcessTransactionAsync(transaction.Id, TransactionStatus.Success, TransactionType.Deposit);
                    await grid0.Reload();
                }
            }
            catch (Exception ex)
            {
                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Error,
                    Summary = $"Error",
                    Detail = $"Unable to complete Transaction"
                });
            }
        }

        protected async Task GridWithdrawButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Transaction transaction)
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")))
            {
                NotificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not allowed to perform this action.");
                return;
            }
            try
            {
                if (await DialogService.Confirm("Are you sure you want to allow withdrawl?") == true)
                {
                    transaction.Status = TransactionStatus.Success;
                    await lotoService.ProcessTransactionAsync(transaction.Id, TransactionStatus.Success, TransactionType.Withdrawal);
                    await grid0.Reload();
                }
            }
            catch (Exception ex)
            {
                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Error,
                    Summary = $"Error",
                    Detail = $"Unable to complete Transaction"
                });
            }
        }
        protected async Task GridWithdrawRejectButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Transaction transaction)
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")))
            {
                NotificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not allowed to perform this action.");
                return;
            }
            try
            {
                if (await DialogService.Confirm("Are you sure you want to reject withdrawl?") == true)
                {
                    transaction.Status = TransactionStatus.Reject;
                    await lotoService.ProcessTransactionAsync(transaction.Id, TransactionStatus.Reject, TransactionType.Withdrawal);
                    await grid0.Reload();
                }
            }
            catch (Exception ex)
            {
                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Error,
                    Summary = $"Error",
                    Detail = $"Unable to complete Transaction"
                });
            }
        }
        protected async Task GridDepositRejectButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Transaction transaction)
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")))
            {
                NotificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not allowed to perform this action.");
                return;
            }
            try
            {
                if (await DialogService.Confirm("Are you sure you want to reject Deposit?") == true)
                {
                    transaction.Status = TransactionStatus.Success;
                    await lotoService.ProcessTransactionAsync(transaction.Id, TransactionStatus.Reject, TransactionType.Deposit);
                    await grid0.Reload();
                }
            }
            catch (Exception ex)
            {
                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Error,
                    Summary = $"Error",
                    Detail = $"Unable to complete Transaction"
                });
            }
        }

        protected bool IsTransactionSuccessful(Transaction transaction)
        {
            return transaction.Status == TransactionStatus.Success;
        }
        protected bool IsTransactionReject(Transaction transaction)
        {
            return transaction.Status == TransactionStatus.Reject;
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await lotoService.ExportTransactionsToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Player",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Transactions");
            }

            if (args == null || args.Value == "xlsx")
            {
                await lotoService.ExportTransactionsToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Player",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Transactions");
            }
        }
    }
}