using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;
using Grandivydashboard.Models.App;
using System.Security.Cryptography;
using System.Text;

namespace Grandivydashboard.Components.Pages
{
    public partial class PlayerPasswordView : ComponentBase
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

        protected Grandivydashboard.Models.App.Player player;

        [Inject]
        protected SecurityService Security { get; set; }

        [Parameter]
        public bool ShowClose { get; set; } = true;

        [Parameter]
        public Guid Id { get; set; }

        [Parameter]
        public Player Player { get; set; }

        [Parameter]
        public bool IsResetPassword { get; set; }

        protected bool errorVisible;
        private readonly RandomNumberGenerator _rng = RandomNumberGenerator.Create();

        protected override async Task OnInitializedAsync()
        {
            player = await lotoService.GetPlayerById(Id);
            if (IsResetPassword)
            {
                player.Password = "";
            }
            else
            {
                player.FundPassword = "";
            }
        }

        protected async Task FormSubmit()
        {
            try
            {
                if (IsResetPassword)
                {
                    player.Password = HashPassword(player.Password);
                }
                await lotoService.UpdatePlayer(Id, player);
                DialogService.Close(true);
            }
            catch (Exception ex)
            {
                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Error,
                    Summary = $"Error",
                    Detail = $"{ex.InnerException}"
                });
                errorVisible = true;
            }
        }

        private string HashPassword(string password)
        {
            // Generate salt
            byte[] saltBytes = new byte[128 / 8];
            _rng.GetBytes(saltBytes);
            string salt = Convert.ToBase64String(saltBytes);

            // Hash password with salt
            using (var hmac = new HMACSHA256(saltBytes))
            {
                var passwordBytes = Encoding.UTF8.GetBytes(password);
                var hashBytes = hmac.ComputeHash(passwordBytes);
                string hash = Convert.ToBase64String(hashBytes);

                // Combine salt and hash
                return $"{salt}:{hash}";
            }
        }
    }
}