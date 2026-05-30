using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Grandivydashboard.Models.App;
using Microsoft.AspNetCore.Components.Authorization;
using Websocket.Client;
using System.Text.Json;

namespace Grandivydashboard.Components.Pages
{
    public partial class AddAnnouncement
    {
        [Inject]
        AuthenticationStateProvider AuthenticationStateProvider { get; set; }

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
        IList<Guid> selecteds = new Guid[] { };
        IEnumerable<Player> players = new List<Player>();
        protected bool errorVisible;
        protected Grandivydashboard.Models.App.Announcement announcement;
        [Inject]
        protected SecurityService Security { get; set; }

        protected override async Task OnInitializedAsync()
        {
            announcement = new Grandivydashboard.Models.App.Announcement();
            players = (await lotoService.GetPlayers()).ToList();
        }

        void OnChange(string value, string name)
        {

        }

        protected async Task FormSubmit()
        {
            try
            {
                // // Connect to the WebSocket server
                var url = new Uri("wss://a1t3yzmks4.execute-api.ap-south-1.amazonaws.com/production/?userId=cms&deviceId=server");
                WebsocketClient _client = new WebsocketClient(url);
                await _client.Start();
                announcement.CreatedAt = DateTime.Now;
                await lotoService.CreateAnnouncement(announcement);
                foreach (var item in selecteds)
                {
                    await lotoService.CreatePlayerAnnouncement(
                        new PlayerAnnouncement()
                        {
                            Id = Guid.NewGuid(),
                            AnnouncementId = announcement.Id,
                            PlayerId = item,
                            CreatedAt = announcement.CreatedAt
                        });

                    // prepare the message to be sent
                    var message = new
                    {
                        action = "sendMessage",
                        message = announcement.Message,
                        toUserId = item,
                    };
                    // serialize the message to JSON
                    // send the message to the server
                    var json = JsonSerializer.Serialize(message);
                    _client.Send(json);
                }
                await _client.Stop(System.Net.WebSockets.WebSocketCloseStatus.NormalClosure, "Client closing");

                NavigationManager.NavigateTo("announcements");
            }
            catch (Exception ex)
            {
                errorVisible = true;
            }
        }

        protected async Task CancelButtonClick(MouseEventArgs args)
        {
            NavigationManager.NavigateTo("announcements");
        }
    }
}