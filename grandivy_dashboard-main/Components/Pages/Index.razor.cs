using Grandivydashboard.Models.DynamoDB;
using Grandivydashboard.Services;

// using Grandivydashboard.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Radzen;
using Radzen.Blazor;

namespace Grandivydashboard.Components.Pages
{
    public partial class Index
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
        protected static NotificationService NotificationService { get; set; }

        [Inject]
        protected SecurityService Security { get; set; }

        [Inject]
        public AppDbService lotoService { get; set; }

        [Inject]
        public DynamoDbService DynamoDbService { get; set; }

        bool responsive = true;

        Variant variant = Variant.Filled;

        int totalPlayerCount = 0;
        int totalBetCountLast7Days = 0;
        int totalGameCount = 0;

        protected RadzenDataGrid<Grandivydashboard.Models.App.Player> grid0;
        protected IEnumerable<Grandivydashboard.Models.App.Player> allplayers;

        protected IEnumerable<Grandivydashboard.Models.App.Player> players;

        protected IEnumerable<Grandivydashboard.Models.App.Notification> notifications;
        protected RadzenDataGrid<Grandivydashboard.Models.App.Notification> grid1;

        public IDictionary<string, Type> playerColumns { get; set; }

        private DotNetObjectReference<Index> _dotNetObjectRef;
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            // Get all items as DeviceConnection objects
             var connections = await DynamoDbService.ScanAllItemsAsync<UserConnection>();


            // allplayers = await lotoService.GetPlayers();
            // var playerIds = await FetchPlayerStatuses();
            // var playerIds = new List<string>();
            // players = allplayers.Where(player => playerIds.Contains(player.Id.ToString())).ToList();

            // Fetch additional data
            totalPlayerCount = await lotoService.GetTotalPlayerCount();
            totalBetCountLast7Days = await lotoService.GetTotalBetCountLast7Days();
            totalGameCount = await lotoService.GetTotalGameCount();

            var query = new Query
            {
                Filter = "",
                FilterParameters = Array.Empty<object>(),
                Top = 10
            };

            foreach (var item in connections)
            {
                Guid id = Guid.Parse(item.UserId.Replace("USER#", ""));
                query.Filter += string.IsNullOrEmpty(query.Filter)
                    ? $@"i => i.Id == @{query.FilterParameters.Length}"
                    : $@" || i.Id == @{query.FilterParameters.Length}";
                query.FilterParameters = query.FilterParameters.Append(id).ToArray();
            }

            players = await lotoService.GetPlayers(query);

            notifications = await lotoService.GetNotifications(new Query { Filter = $@"i => i.IsViewed.Equals(@0)", FilterParameters = new object[] { false }, Expand = "Player" });

            _dotNetObjectRef = DotNetObjectReference.Create(this);
        }

        public DotNetObjectReference<Index> GetComponentReference()
        {
            return _dotNetObjectRef;
        }

        protected async Task OpenDialog(Grandivydashboard.Models.App.Notification args)
        {
            if (args.NotificationType == Models.App.NotificationType.Withdrawal)
            {
                NavigationManager.NavigateTo($"transactions/{args.RelatedId}/transaction");
            }
            else
            {
                NavigationManager.NavigateTo($"edit-notification/{args.Id}");
            }
        }
    }
}