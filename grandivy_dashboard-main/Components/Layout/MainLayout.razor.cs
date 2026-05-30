using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Radzen;
using Radzen.Blazor;

namespace Grandivydashboard.Components.Layout
{
    public partial class MainLayout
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

        private bool sidebarExpanded = true;

        [Inject]
        protected SecurityService Security { get; set; }

        void SidebarToggleClick()
        {
            sidebarExpanded = !sidebarExpanded;
        }

        protected void ProfileMenuClick(RadzenProfileMenuItem args)
        {
            if (args.Value == "Logout")
            {
                Security.Logout();
            }
        }

        /*********************************** Theme Change ***********************************/
        private bool isDarkTheme = false;

        private async Task ToggleTheme(bool value)
        {
            isDarkTheme = value;
            var theme = isDarkTheme ? "css/material3-dark.css?v=5.9.8.0" : "css/material3.css?v=5.9.8.0";
            await JSRuntime.InvokeVoidAsync("changeTheme", theme);
        }
        /*********************************** Theme Change ***********************************/
    }
}
