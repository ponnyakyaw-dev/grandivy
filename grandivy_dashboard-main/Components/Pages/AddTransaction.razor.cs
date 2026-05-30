using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using System.Transactions;
using Grandivydashboard.Models.App;

namespace Grandivydashboard.Components.Pages
{
    public partial class AddTransaction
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

        protected TransactionType selectedEnum { get; set; } = TransactionType.Deposit; // Default to Adjustment
        protected Models.App.TransactionStatus selectedStatus { get; set; } = Models.App.TransactionStatus.Success;


        protected override async Task OnInitializedAsync()
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")))
            {
                NavigationManager.NavigateTo("not-authorized", true);
                return;
            }

            transaction = new Grandivydashboard.Models.App.Transaction();

            playersForPlayerId = await lotoService.GetPlayers();
        }
        protected bool errorVisible;
        protected Grandivydashboard.Models.App.Transaction transaction;

        protected IEnumerable<Grandivydashboard.Models.App.Player> playersForPlayerId;

        [Inject]
        protected SecurityService Security { get; set; }

        protected readonly List<TransactionType> AllowedTransactionTypes = new()
        {
            TransactionType.Deposit,
            TransactionType.SystemError,
            TransactionType.Bonus,
            TransactionType.TransferAmount,
        };

        protected readonly List<Models.App.TransactionStatus> AllowedTransactionStatus = new()
        {
            Models.App.TransactionStatus.Success
        };

        protected async Task FormSubmit()
        {
            try
            {
                if (!AllowedTransactionTypes.Contains(selectedEnum))
                {
                    errorVisible = true;
                    return;
                }

                transaction.TransactionType = selectedEnum;
                transaction.Status = selectedStatus;
                transaction.TransactionTime = DateTime.UtcNow;
                transaction.AgentId = Guid.Parse(Security.User.Id);
                transaction.UpdatedAt = DateTime.UtcNow;
                transaction.TransactionTime = DateTime.UtcNow;
                await lotoService.UpdateWalletWithTransaction(transaction.PlayerId, transaction.Amount, transaction.TransactionTime);

                await lotoService.CreateTransaction(transaction);
                DialogService.Close(transaction);
                NavigationManager.NavigateTo($"transactions");
            }
            catch (Exception ex)
            {
                errorVisible = true;
            }
        }

        protected async Task CancelButtonClick(MouseEventArgs args)
        {
            // DialogService.Close(null);
            NavigationManager.NavigateTo($"transactions");
        }
    }
}