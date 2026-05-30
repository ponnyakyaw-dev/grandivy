using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;
using Grandivydashboard.Models.App;

namespace Grandivydashboard.Components.Pages
{
    public partial class Players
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

        protected IEnumerable<Grandivydashboard.Models.App.Player> players;

        protected RadzenDataGrid<Grandivydashboard.Models.App.Player> grid0;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        private DialogSettings _settings;

        protected async Task Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            await grid0.GoToPage(0);

            var query = new Query
            {
                Filter = $@"b => b.Username.Contains(@0)",
                FilterParameters = new object[] { search },
                Expand = "PlayerInvitationCode",
                OrderBy = "CreatedAt desc"
            };

            // If LoggedIn user is not Admin, allow to see Players related
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")))
            {
                query.Filter += $@" && b => b.PlayerInvitationCode.AgentId == @1";
                query.FilterParameters = new object[] { search, Guid.Parse(Security.User.Id) };
            }

            players = await lotoService.GetPlayers(query);

        }
        protected override async Task OnInitializedAsync()
        {
            var query1 = new Query
            {
                Select = "Id, Username, CreatedAt, LastLoginAt, FailedLoginAttempts, IsLocked",
                Expand = "PlayerInvitationCode",
                OrderBy = "CreatedAt desc"
            };

            players = await lotoService.GetPlayers(query1);
        }

        private async void PasswordDialog(Player player)
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")) ||
                Security.User.Roles.Any(role => role.Name.Contains("P1")))
            {
                NotificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not allowed to perform this action.");
                return;
            }

            await DialogService.OpenAsync<PlayerPasswordView>($"Player: {player.Username}",
               new Dictionary<string, object>() { { "Id", player.Id }, { "Player", player }, { "IsResetPassword", true } },
               new DialogOptions()
               {
                   Resizable = true,
                   Draggable = true,
                   Width = Settings != null ? Settings.Width : "500px",
                   Height = Settings != null ? Settings.Height : "330px",
                   Left = Settings != null ? Settings.Left : null,
                   Top = Settings != null ? Settings.Top : null
               }); ;
        }

        private async void FundPasswordDialog(Player player)
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")) ||
                Security.User.Roles.Any(role => role.Name.Contains("P1")))
            {
                NotificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not allowed to perform this action.");
                return;
            }

            await DialogService.OpenAsync<PlayerPasswordView>($"Player: {player.Username}",
               new Dictionary<string, object>() { { "Id", player.Id }, { "Player", player }, { "IsResetPassword", false } },
               new DialogOptions()
               {
                   Resizable = true,
                   Draggable = true,
                   Width = Settings != null ? Settings.Width : "500px",
                   Height = Settings != null ? Settings.Height : "330px",
                   Left = Settings != null ? Settings.Left : null,
                   Top = Settings != null ? Settings.Top : null
               }); ;
        }

        private async Task TransferAction(Player player)
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")) ||
                Security.User.Roles.Any(role => role.Name.Contains("P1")))
            {
                NotificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not allowed to perform this action.");
                return;
            }

            bool newTransferState = !player.Transfer;
            string actionText = newTransferState ? "Enable" : "Disable";

            try
            {
                if (await DialogService.Confirm($"Are you sure you want to {actionText} Transfer for this player?") == true)
                {
                    player.Transfer = newTransferState;

                    var updateResult = await lotoService.UpdatePlayer(player.Id, player);

                    if (updateResult != null)
                    {
                        NotificationService.Notify(new NotificationMessage
                        {
                            Severity = NotificationSeverity.Success,
                            Summary = "Success",
                            Detail = $"Transfer has been {actionText}d successfully."
                        });

                        await grid0.Reload();
                    }
                }
            }
            catch (Exception)
            {
                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Error,
                    Summary = "Error",
                    Detail = $"Unable to {actionText} Transfer"
                });
            }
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


        protected string IsBanned(Grandivydashboard.Models.App.Player player)
        {
            return player != null && (player.Status == PlayerStatus.Banned) ? "Unban" : "Ban";
        }


        protected async Task GridPlayerBanButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Player player)
        {
            if (Security.User.Roles.Any(role => role.Name.Contains("P2")) ||
                Security.User.Roles.Any(role => role.Name.Contains("P1")))
            {
                NotificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not allowed to perform this action.");
                return;
            }

            var banStatus = IsBanned(player);
            PlayerStatus status = banStatus == "Ban" ? PlayerStatus.Banned : PlayerStatus.Active;
            player.Status = status;

            try
            {
                if (await DialogService.Confirm($"Are you sure you want to {banStatus} this record?") == true)
                {
                    var updateResult = await lotoService.UpdatePlayer(player.Id, player);

                    if (updateResult != null)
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
                    Detail = $"Unable to {banStatus} Player"
                });
            }
        }





        void RowExpand(Grandivydashboard.Models.App.Player player)
        {
            player.Bets = lotoService.GetBets(new Query
            {
                Filter = $@"b => b.PlayerId.Equals(@0)",
                FilterParameters = new object[] { player.Id }
            }).Result.ToList();
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {

        }

        protected async Task EditRow(Grandivydashboard.Models.App.Player args)
        {

        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Player player)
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
                    var deleteResult = await lotoService.DeletePlayer(player.Id);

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
                    Detail = $"Unable to delete Player"
                });
            }
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await lotoService.ExportPlayersToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "PlayerInvitationCode",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Players");
            }

            if (args == null || args.Value == "xlsx")
            {
                await lotoService.ExportPlayersToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "PlayerInvitationCode",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Players");
            }
        }
    }

    public class DialogSettings
    {
        public string Width { get; set; }
        public string Height { get; set; }
        public string Left { get; set; }
        public string Top { get; set; }
    }
}