using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;
using Grandivydashboard.Models.App;

namespace Grandivydashboard.Components.Pages
{
    public partial class Rooms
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

        protected IEnumerable<Grandivydashboard.Models.App.Room> rooms;

        protected RadzenDataGrid<Grandivydashboard.Models.App.Room> grid0;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        GameTable draggedItem;

        protected IList<GameTable> selectedRecords;

        SubRoom draggedSubRoom;

        protected IList<SubRoom> selectedSubRooms;

        protected async Task Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            await grid0.GoToPage(0);

            rooms = await lotoService.GetRooms(new Query
            {
                Filter = $@"i => i.Name.Contains(@0) || i.Game.Name.Contains(@0)",
                FilterParameters = new object[] { search },
                Expand = "Game",
                OrderBy = "Game.Name asc, Name asc"
            });
        }
        protected override async Task OnInitializedAsync()
        {
            rooms = await lotoService.GetRooms(new Query
            {
                // Filter = $@"i => i.Name.Contains(@0)  || i.Game.Name.Contains(@0)", 
                // FilterParameters = new object[] { search }, 
                Expand = "Game",
                OrderBy = "Game.Name asc, Name asc"
            });
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            // await DialogService.OpenAsync<AddRoom>("Add Room", null);
            // await grid0.Reload();
            NavigationManager.NavigateTo("add-room");
        }

        protected async Task EditRow(Grandivydashboard.Models.App.Room args)
        {
            // await DialogService.OpenAsync<EditRoom>("Edit Room", new Dictionary<string, object> { {"Id", args.Id} });
            NavigationManager.NavigateTo($"edit-room/{args.Id}");
        }

        private async void SubRoomRowRender(RowRenderEventArgs<SubRoom> args, Room room)
        {
            if (room.SubRooms == null) return;

            var subRoomList = room.SubRooms.ToList(); // Convert to List for easier manipulation

            args.Attributes.Add("title", "Drag row to reorder");
            args.Attributes.Add("style", "cursor:grab");
            args.Attributes.Add("draggable", "true");
            args.Attributes.Add("ondragover", "event.preventDefault();event.target.closest('.rz-data-row').classList.add('my-class')");
            args.Attributes.Add("ondragleave", "event.target.closest('.rz-data-row').classList.remove('my-class')");
            args.Attributes.Add("ondragstart", EventCallback.Factory.Create<DragEventArgs>(this, () =>
            {
                draggedSubRoom = args.Data;
            }));
            args.Attributes.Add("ondrop", EventCallback.Factory.Create<DragEventArgs>(this, async () =>
            {
                try
                {
                    var draggedIndex = subRoomList.IndexOf(draggedSubRoom);
                    var droppedIndex = subRoomList.IndexOf(args.Data);

                    if (draggedIndex != -1 && droppedIndex != -1)
                    {
                        // Remove and reinsert to reorder
                        subRoomList.RemoveAt(draggedIndex);
                        subRoomList.Insert(
                            draggedIndex <= droppedIndex ? droppedIndex : droppedIndex,
                            draggedSubRoom
                        );

                        // Update the original collection
                        room.SubRooms = new List<SubRoom>(subRoomList);

                        var subRoomOrders = subRoomList.Select((table, index) => new SubRoomOrder
                        {
                            Id = table.Id,
                            Order = index
                        }).ToList();

                        // Update order in database
                        await lotoService.UpdateSubRoomOrder(subRoomOrders);

                        // Force UI refresh
                        StateHasChanged();
                    }

                    // Clean up visual feedback
                    await JSRuntime.InvokeVoidAsync(
                        "eval",
                        "document.querySelector('.my-class')?.classList.remove('my-class')"
                    );
                }
                catch (Exception ex)
                {
                    NotificationService.Notify(new NotificationMessage
                    {
                        Severity = NotificationSeverity.Error,
                        Summary = "Error",
                        Detail = "Failed to reorder items"
                    });
                }
            }));
        }

        private async void RowRender(RowRenderEventArgs<GameTable> args, SubRoom subroom)
        {
            if (subroom.GameTables == null) return;

            var gameTablesList = subroom.GameTables.ToList(); // Convert to List for easier manipulation

            args.Attributes.Add("title", "Drag row to reorder");
            args.Attributes.Add("style", "cursor:grab");
            args.Attributes.Add("draggable", "true");
            args.Attributes.Add("ondragover", "event.preventDefault();event.target.closest('.rz-data-row').classList.add('my-class')");
            args.Attributes.Add("ondragleave", "event.target.closest('.rz-data-row').classList.remove('my-class')");
            args.Attributes.Add("ondragstart", EventCallback.Factory.Create<DragEventArgs>(this, () =>
            {
                draggedItem = args.Data;
            }));
            args.Attributes.Add("ondrop", EventCallback.Factory.Create<DragEventArgs>(this, async () =>
            {
                try
                {
                    var draggedIndex = gameTablesList.IndexOf(draggedItem);
                    var droppedIndex = gameTablesList.IndexOf(args.Data);

                    if (draggedIndex != -1 && droppedIndex != -1)
                    {
                        // Remove and reinsert to reorder
                        gameTablesList.RemoveAt(draggedIndex);
                        gameTablesList.Insert(
                            draggedIndex <= droppedIndex ? droppedIndex : droppedIndex,
                            draggedItem
                        );

                        // Update the original collection
                        subroom.GameTables = new List<GameTable>(gameTablesList);

                        var gameTableOrders = gameTablesList.Select((table, index) => new GameTableOrder
                        {
                            Id = table.Id,
                            Order = index
                        }).ToList();

                        // Update order in database
                        await lotoService.UpdateGameTableOrder(gameTableOrders);

                        // Force UI refresh
                        StateHasChanged();
                    }

                    // Clean up visual feedback
                    await JSRuntime.InvokeVoidAsync(
                        "eval",
                        "document.querySelector('.my-class')?.classList.remove('my-class')"
                    );
                }
                catch (Exception ex)
                {
                    NotificationService.Notify(new NotificationMessage
                    {
                        Severity = NotificationSeverity.Error,
                        Summary = "Error",
                        Detail = "Failed to reorder items"
                    });
                }
            }));
        }

        async void SubRoomExpand(Room room)
        {
            if (room.SubRooms == null)
            {
                room.SubRooms = (await lotoService.GetSubRooms(new Query
                {
                    Filter = $@"i => i.RoomId == @0",
                    FilterParameters = new object[] { room.Id },
                    OrderBy = "Sort asc"
                })).ToList();
            }
        }

        async void GameTableExpand(SubRoom subroom)
        {
            if (subroom.GameTables == null)
            {
                subroom.GameTables = (await lotoService.GetGameTables(new Query
                {
                    Filter = $@"i => i.SubRoomId == @0",
                    FilterParameters = new object[] { subroom.Id },
                    OrderBy = "Sort asc"
                })).ToList();
            }
        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, Grandivydashboard.Models.App.Room room)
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
                    var deleteResult = await lotoService.DeleteRoom(room.Id);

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
                    Detail = $"Unable to delete Room"
                });
            }
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            if (args?.Value == "csv")
            {
                await lotoService.ExportRoomsToCSV(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Game",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Rooms");
            }

            if (args == null || args.Value == "xlsx")
            {
                await lotoService.ExportRoomsToExcel(new Query
                {
                    Filter = $@"{(string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter)}",
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Game",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Rooms");
            }
        }
    }
}