using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace Grandivydashboard.Components.Pages
{
    public partial class AddApplicationUser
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

        protected IEnumerable<Grandivydashboard.Models.ApplicationRole> roles;
        protected Grandivydashboard.Models.ApplicationUser user;
        protected IEnumerable<string> userRoles = Enumerable.Empty<string>();
        protected string error;
        protected bool errorVisible;

        [Inject]
        protected SecurityService Security { get; set; }

        protected override async Task OnInitializedAsync()
        {
            user = new Grandivydashboard.Models.ApplicationUser();

            roles = await Security.GetRoles();
        }

        protected async Task FormSubmit(Grandivydashboard.Models.ApplicationUser user)
        {
            try
            {
                if (Security.User.Roles.Any(role => role.Name.Contains("P2")) ||
                   Security.User.Roles.Any(role => role.Name.Contains("P1")))
                {
                    NotificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not allowed to perform this action.");
                    return;
                }

                user.Roles = roles.Where(role => userRoles.Contains(role.Id)).ToList();
                await Security.CreateUser(user);
                DialogService.Close(null);
            }
            catch (Exception ex)
            {
                errorVisible = true;
                error = ex.Message;
            }
        }

        protected async Task CancelClick()
        {
            DialogService.Close(null);
        }
    }
}