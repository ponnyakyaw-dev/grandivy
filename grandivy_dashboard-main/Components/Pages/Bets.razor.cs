using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;
using Grandivydashboard.Models.App;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Globalization;
using System.Threading.Tasks;
using System.Text.Json;
using System.Data;

namespace Grandivydashboard.Components.Pages
{
    public partial class Bets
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

        protected IEnumerable<Grandivydashboard.Models.App.Bet> bets;
        protected IEnumerable<Grandivydashboard.Models.App.Wallet> wallets;
        // Inside public partial class Bets
        private CancellationTokenSource _searchCancellationTokenSource = new CancellationTokenSource();


        // protected RadzenDataGrid<Grandivydashboard.Models.App.Bet> grid0;
        RadzenDataGrid<BetViewModel> grid0;

        protected string search = "";

        List<BetViewModel> betViewModels;
        int totalCount = 0;
        private bool isBetLoading = false;
        private bool loadingInitialBet = true;

        [Inject]
        protected SecurityService Security { get; set; }

        private DialogSettings _settings;

        protected async Task Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            // 1. Cancel the previous search task if it's still running
            _searchCancellationTokenSource.Cancel();

            // 2. Create a new token source for the current request
            _searchCancellationTokenSource = new CancellationTokenSource();
            var token = _searchCancellationTokenSource.Token;

            // 3. Add the delay (e.g., 400 milliseconds)
            try
            {
                await Task.Delay(400, token); // 🚨 Delay added here

                // 4. Check if cancellation was requested while we were waiting
                if (token.IsCancellationRequested)
                {
                    return; // A new keystroke came in; abort this search request
                }
            }
            catch (TaskCanceledException)
            {
                return; // Handle the exception if Task.Delay was cancelled
            }

            // 5. If we reach here, the user paused, proceed with the actual search:
            await grid0.GoToPage(0);

            await LoadBets(new LoadDataArgs
            {
                Skip = 0,
                Top = grid0.PageSize
            });
        }


        protected override async Task OnInitializedAsync()
        {
            //betViewModels = new();
            // var query1 = new Query
            // {
            //     Expand = "Player, Round, SubRoom, SubRoom.GameTables",
            //     OrderBy = "CreatedAt desc",
            //     Top = 50
            // };

            // bets = await lotoService.GetBets(query1);
            // betViewModels = bets.Select(b => new BetViewModel { Bet = b, SelectedGameName = b.GameTableName }).ToList();
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            NavigationManager.NavigateTo("add-bet");
        }

        protected async Task EditRow(Grandivydashboard.Models.App.Bet args)
        {
            // await DialogService.OpenAsync<EditBet>("Edit Bet", new Dictionary<string, object> { {"Id", args.Id} });
            NavigationManager.NavigateTo($"edit-bet/{args.Id}");
        }

        protected string ConvertToYangonTime(DateTime utcTime)
        {
            var yangonTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Myanmar Standard Time");
            var yangonTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, yangonTimeZone);
            return yangonTime.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
        }

        protected List<GameTable> GetGameTables(Grandivydashboard.Models.App.Bet bet)
        {
            return bet.SubRoom.GameTables.ToList();
        }

        protected string CalculatedResult(BetViewModel betVm)
        {
            var betRule = JsonSerializer.Deserialize<BetRule>(betVm.Bet.BetRule);
            // var gameRule = JsonSerializer.Deserialize<GameRule>(round.SubRoom.GameRules!);

            // This is actual result from the round
            var results = betVm.Bet.Round.Result!.Split(',').Select(decimal.Parse).ToArray();

            // Replace placeholders in the rule with actual results
            object[] objs = results.Cast<object>().ToArray();
            string finalRule = string.Format(betRule!.Rule, objs);

            // Now evaluate the rule using DataTable.Compute
            try
            {
                // Use DataTable.Compute to evaluate the finalRule
                var table = new DataTable();
                var result = table.Compute(finalRule, null);
                var isWin = Convert.ToBoolean(result);
                if (isWin)
                {
                    return BetStatus.Win.ToString();
                }
                else
                {
                    return BetStatus.Lose.ToString();
                }
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        protected async Task ChangeBet(BetViewModel betVm)
        {
            // Access the original Bet model via the view model's property
            var originalBet = betVm.Bet;

            // The new selected value is available in betVm.SelectedGameName
            Console.WriteLine($"Bet ID: {originalBet.Id}, New Selected Game: {betVm.SelectedGameName}");

            // Now you can update the original model's property
            originalBet.GameTableName = betVm.SelectedGameName;


            // Find the bet by Id  
            var bet = bets.FirstOrDefault(b => b.Id == betVm.Bet.Id);


            if (bet != null)
            {
                Console.WriteLine("Bet data exitst.");
                var firstLayout = bet?.SubRoom?.GameTables.FirstOrDefault(g => g.FirstLayoutName == betVm.SelectedGameName);
                var secondayout = bet?.SubRoom?.GameTables.FirstOrDefault(g => g.SecondLayoutName == betVm.SelectedGameName);


                if (firstLayout != null)
                {
                    bet.GameTableName = firstLayout.FirstLayoutName;
                    bet.BetRule = firstLayout.FirstRule;
                    Console.WriteLine("progress in first layout");
                }
                else
                {
                    bet.GameTableName = secondayout.SecondLayoutName;
                    bet.BetRule = secondayout.SecondRule;
                    Console.WriteLine("progress in second layout");
                }
                await lotoService.UpdateBet(bet.Id, bet);
                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Success,
                    Summary = "Success",
                    Detail = "Successfully changed bet.",
                    Duration = 3000 // milliseconds = 3 seconds
                });
            }
            // Reload the data grid to reflect any changes
            await grid0.Reload();
        }

        private async void OpenDialog(Bet bet)
        {
            await DialogService.OpenAsync<BetView>($"Round No. {bet.Round.RoundNumber} by {bet.Player.Username}",
               new Dictionary<string, object>() { { "Bet", bet }, { "Player", bet.Player } },
               new DialogOptions()
               {
                   Resizable = true,
                   Draggable = true,
                   Width = Settings != null ? Settings.Width : "700px",
                   Height = Settings != null ? Settings.Height : "900px",
                   Left = Settings != null ? Settings.Left : null,
                   Top = Settings != null ? Settings.Top : null
               }); ;
        }

        public DialogSettings Settings
        {
            get
            {
                return _settings;
            }
            set
            {
                if (_settings != value)
                {
                    _settings = value;
                }
            }
        }

        protected async Task GridBetSwitchButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Bet bet)
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P1")))
            {
                NotificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not allowed to perform this action.");
                return;
            }
            try
            {
                if (await DialogService.Confirm("Are you sure you want to change this record?") == true)
                {
                    var transaction = await lotoService.GetTransactionByBetId(bet.Id);

                    var wallet = transaction.Player.Wallet;

                    if (transaction != null)
                    {
                        // if (wallet.Balance <= bet.Amount)
                        if (wallet.Balance < bet.Payout)
                        {
                            NotificationService.Notify(new NotificationMessage
                            {
                                Severity = NotificationSeverity.Error,
                                Summary = "Error",
                                Detail = "user's wallet is Insufficient to update this bet status."
                            });
                            return;

                        }
                        transaction.TransactionType = TransactionType.Bet;
                        // transaction.TransactionTime = DateTime.UtcNow;

                        // transaction.Amount = -bet.Amount;
                        transaction.Amount = -bet.Payout;
                        await lotoService.UpdateTransactionWithTime(transaction.Id, transaction);
                    }

                    if (wallet != null)
                    {
                        wallet.Balance -= bet.Payout;
                        await lotoService.UpdateWallet(wallet.Id, wallet);
                    }

                    bet.BetStatus = BetStatus.Lose;
                    bet.Payout = 0;
                    await lotoService.UpdateBet(bet.Id, bet);
                    await grid0.Reload();
                }
            }
            catch (Exception ex)
            {
                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Error,
                    Summary = $"Error",
                    Detail = $"Unable to change Bet"
                });
            }
        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Bet bet)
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
                    var deleteResult = await lotoService.DeleteBet(bet.Id);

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
                    Detail = $"Unable to delete Bet"
                });
            }
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await lotoService.ExportBetsToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Player,GameInstance",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Bets");
            }

            if (args == null || args.Value == "xlsx")
            {
                await lotoService.ExportBetsToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Player,GameInstance",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Bets");
            }
        }



        private async Task LoadBets(LoadDataArgs args)
        {
            if (isBetLoading) return;
            try
            {

                isBetLoading = true;
                // Build Radzen Query object dynamically
                var query = new Query
                {
                    Expand = "Player, Round, SubRoom, SubRoom.GameTables",
                    OrderBy = !string.IsNullOrEmpty(args.OrderBy) ? args.OrderBy : "CreatedAt desc",
                    Skip = args.Skip, // ✅ skip previous pages
                    Top = args.Top,   // ✅ take only current page size (e.g. 50)
                };

                if (!string.IsNullOrEmpty(search))
                {
                    query.Filter = $@"b => (b.Player.Username.Contains(@0) || b.SubRoom.Name.Contains(@0))";
                    query.FilterParameters = new object[] { search };

                    // If the user has role P2, add agent filter
                    if (Security.User.Roles.Any(role => role.Name.Contains("P2")))
                    {
                        query.Filter += $@" && b => b.Player.PlayerInvitationCode.AgentId == @1";
                        query.FilterParameters = new object[] { search, Guid.Parse(Security.User.Id) };
                    }
                }

                // Call service
                bets = await lotoService.GetBets(query);
                totalCount = await lotoService.GetBetsCount();

                // Total count (for paging summary)
                //count = await lotoService.GetBetsCount(); // optional helper for total records

                betViewModels = bets.Select(b => new BetViewModel
                {
                    Bet = b,
                    SelectedGameName = b.GameTableName
                }).ToList();

                //check first loading bet
                if (loadingInitialBet == true)
                {
                    loadingInitialBet = false;
                }
            }
            finally
            {
                isBetLoading = false;
                StateHasChanged();
            }
        }

    }
}