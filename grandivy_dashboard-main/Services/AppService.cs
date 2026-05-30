using System;
using System.Data;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Radzen;
using Grandivydashboard.Data;
using Grandivydashboard.Models.App;

namespace Grandivydashboard
{
    public partial class AppService
    {
        public ApplicationContext Context
        {
            get
            {
                return this.context;
            }
        }

        public readonly ApplicationContext context;
        public readonly NavigationManager navigationManager;

        public AppService(ApplicationContext context, NavigationManager navigationManager)
        {
            this.context = context;
            this.navigationManager = navigationManager;
        }

        public void Reset() => Context.ChangeTracker.Entries().Where(e => e.Entity != null).ToList().ForEach(e => e.State = EntityState.Detached);

        public void ApplyQuery<T>(ref IQueryable<T> items, Query query = null)
        {
            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Filter))
                {
                    if (query.FilterParameters != null)
                    {
                        items = items.Where(query.Filter, query.FilterParameters);
                    }
                    else
                    {
                        items = items.Where(query.Filter);
                    }
                }

                if (!string.IsNullOrEmpty(query.OrderBy))
                {
                    items = items.OrderBy(query.OrderBy);
                }

                if (query.Skip.HasValue)
                {
                    items = items.Skip(query.Skip.Value);
                }

                if (query.Top.HasValue)
                {
                    items = items.Take(query.Top.Value);
                }
            }
        }


        public async Task ExportAnnouncementsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/announcements/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/announcements/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportAnnouncementsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/announcements/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/announcements/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnAnnouncementsRead(ref IQueryable<Grandivydashboard.Models.App.Announcement> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.Announcement>> GetAnnouncements(Query query = null)
        {
            var items = Context.Announcements.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnAnnouncementsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnAnnouncementGet(Grandivydashboard.Models.App.Announcement item);
        partial void OnGetAnnouncementById(ref IQueryable<Grandivydashboard.Models.App.Announcement> items);


        public async Task<Grandivydashboard.Models.App.Announcement> GetAnnouncementById(Guid id)
        {
            var items = Context.Announcements
                              .AsNoTracking()
                              .Where(i => i.Id == id);


            OnGetAnnouncementById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnAnnouncementGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnAnnouncementCreated(Grandivydashboard.Models.App.Announcement item);
        partial void OnAfterAnnouncementCreated(Grandivydashboard.Models.App.Announcement item);

        public async Task<Grandivydashboard.Models.App.Announcement> CreateAnnouncement(Grandivydashboard.Models.App.Announcement announcement)
        {
            OnAnnouncementCreated(announcement);

            var existingItem = Context.Announcements
                              .Where(i => i.Id == announcement.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.Announcements.Add(announcement);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(announcement).State = EntityState.Detached;
                throw;
            }

            OnAfterAnnouncementCreated(announcement);

            return announcement;
        }

        public async Task<Grandivydashboard.Models.App.Announcement> CancelAnnouncementChanges(Grandivydashboard.Models.App.Announcement item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnAnnouncementUpdated(Grandivydashboard.Models.App.Announcement item);
        partial void OnAfterAnnouncementUpdated(Grandivydashboard.Models.App.Announcement item);

        public async Task<Grandivydashboard.Models.App.Announcement> UpdateAnnouncement(Guid id, Grandivydashboard.Models.App.Announcement announcement)
        {
            OnAnnouncementUpdated(announcement);

            var itemToUpdate = Context.Announcements
                              .Where(i => i.Id == announcement.Id)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(announcement);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterAnnouncementUpdated(announcement);

            return announcement;
        }

        partial void OnAnnouncementDeleted(Grandivydashboard.Models.App.Announcement item);
        partial void OnAfterAnnouncementDeleted(Grandivydashboard.Models.App.Announcement item);

        public async Task<Grandivydashboard.Models.App.Announcement> DeleteAnnouncement(Guid id)
        {
            var itemToDelete = Context.Announcements
                              .Where(i => i.Id == id)
                              .Include(i => i.PlayerAnnouncements)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnAnnouncementDeleted(itemToDelete);


            Context.Announcements.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterAnnouncementDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportBetsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/bets/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/bets/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportBetsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/bets/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/bets/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnBetsRead(ref IQueryable<Grandivydashboard.Models.App.Bet> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.Bet>> GetBets(Query query = null)
        {
            var items = Context.Bets.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnBetsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnBetGet(Grandivydashboard.Models.App.Bet item);
        partial void OnGetBetById(ref IQueryable<Grandivydashboard.Models.App.Bet> items);


        public async Task<Grandivydashboard.Models.App.Bet> GetBetById(Guid id)
        {
            var items = Context.Bets
                              .AsNoTracking()
                              .Where(i => i.Id == id);

            items = items.Include(i => i.Round);
            items = items.Include(i => i.Player);

            OnGetBetById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnBetGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnBetCreated(Grandivydashboard.Models.App.Bet item);
        partial void OnAfterBetCreated(Grandivydashboard.Models.App.Bet item);

        public async Task<Grandivydashboard.Models.App.Bet> CreateBet(Grandivydashboard.Models.App.Bet bet)
        {
            OnBetCreated(bet);

            var existingItem = Context.Bets
                              .Where(i => i.Id == bet.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.Bets.Add(bet);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(bet).State = EntityState.Detached;
                throw;
            }

            OnAfterBetCreated(bet);

            return bet;
        }

        public async Task<Grandivydashboard.Models.App.Bet> CancelBetChanges(Grandivydashboard.Models.App.Bet item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnBetUpdated(Grandivydashboard.Models.App.Bet item);
        partial void OnAfterBetUpdated(Grandivydashboard.Models.App.Bet item);

        public async Task<Grandivydashboard.Models.App.Bet> UpdateBet(Guid id, Grandivydashboard.Models.App.Bet bet)
        {
            OnBetUpdated(bet);

            var itemToUpdate = await Context.Bets
                                    .FirstOrDefaultAsync(i => i.Id == id); // Use 'id' parameter

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            // Update only changed values
            Context.Entry(itemToUpdate).CurrentValues.SetValues(bet);
            Context.Entry(itemToUpdate).Property(x => x.CreatedAt).IsModified = false;

            await Context.SaveChangesAsync(); // Await SaveChanges

            OnAfterBetUpdated(bet);

            return bet;
        }


        partial void OnBetDeleted(Grandivydashboard.Models.App.Bet item);
        partial void OnAfterBetDeleted(Grandivydashboard.Models.App.Bet item);

        public async Task<Grandivydashboard.Models.App.Bet> DeleteBet(Guid id)
        {
            var itemToDelete = Context.Bets
                              .Where(i => i.Id == id)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnBetDeleted(itemToDelete);


            Context.Bets.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterBetDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportBetViewsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/betviews/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/betviews/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportBetViewsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/betviews/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/betviews/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnBetViewsRead(ref IQueryable<Grandivydashboard.Models.App.BetView> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.BetView>> GetBetViews(Query query = null)
        {
            var items = Context.BetViews.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnBetViewsRead(ref items);

            return await Task.FromResult(items);
        }

        public async Task ExportGamesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/games/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/games/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportGamesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/games/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/games/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGamesRead(ref IQueryable<Grandivydashboard.Models.App.Game> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.Game>> GetGames(Query query = null)
        {
            var items = Context.Games.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnGamesRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnGameGet(Grandivydashboard.Models.App.Game item);
        partial void OnGetGameById(ref IQueryable<Grandivydashboard.Models.App.Game> items);


        public async Task<Grandivydashboard.Models.App.Game> GetGameById(Guid id)
        {
            var items = Context.Games
                              .AsNoTracking()
                              .Where(i => i.Id == id);


            OnGetGameById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnGameGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnGameCreated(Grandivydashboard.Models.App.Game item);
        partial void OnAfterGameCreated(Grandivydashboard.Models.App.Game item);

        public async Task<Grandivydashboard.Models.App.Game> CreateGame(Grandivydashboard.Models.App.Game game)
        {
            OnGameCreated(game);

            var existingItem = Context.Games
                              .Where(i => i.Id == game.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.Games.Add(game);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(game).State = EntityState.Detached;
                throw;
            }

            OnAfterGameCreated(game);

            return game;
        }

        public async Task<Grandivydashboard.Models.App.Game> CancelGameChanges(Grandivydashboard.Models.App.Game item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnGameUpdated(Grandivydashboard.Models.App.Game item);
        partial void OnAfterGameUpdated(Grandivydashboard.Models.App.Game item);

        public async Task<Grandivydashboard.Models.App.Game> UpdateGame(Guid id, Grandivydashboard.Models.App.Game game)
        {
            OnGameUpdated(game);

            var itemToUpdate = Context.Games
                              .Where(i => i.Id == game.Id)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(game);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterGameUpdated(game);

            return game;
        }

        partial void OnGameDeleted(Grandivydashboard.Models.App.Game item);
        partial void OnAfterGameDeleted(Grandivydashboard.Models.App.Game item);

        public async Task<Grandivydashboard.Models.App.Game> DeleteGame(Guid id)
        {
            var itemToDelete = Context.Games
                              .Where(i => i.Id == id)
                              .Include(i => i.Rooms)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnGameDeleted(itemToDelete);


            Context.Games.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterGameDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportGameTablesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/gametables/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/gametables/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportGameTablesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/gametables/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/gametables/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGameTablesRead(ref IQueryable<Grandivydashboard.Models.App.GameTable> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.GameTable>> GetGameTables(Query query = null)
        {
            var items = Context.GameTables.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnGameTablesRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnGameTableGet(Grandivydashboard.Models.App.GameTable item);
        partial void OnGetGameTableById(ref IQueryable<Grandivydashboard.Models.App.GameTable> items);


        public async Task<Grandivydashboard.Models.App.GameTable> GetGameTableById(Guid id)
        {
            var items = Context.GameTables
                              .AsNoTracking()
                              .Where(i => i.Id == id);

            items = items.Include(i => i.SubRoom).ThenInclude(sr => sr.Room).ThenInclude(room => room.Game);

            OnGetGameTableById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnGameTableGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnGameTableCreated(Grandivydashboard.Models.App.GameTable item);
        partial void OnAfterGameTableCreated(Grandivydashboard.Models.App.GameTable item);

        public async Task<Grandivydashboard.Models.App.GameTable> CreateGameTable(Grandivydashboard.Models.App.GameTable gametable)
        {
            OnGameTableCreated(gametable);

            var existingItem = Context.GameTables
                              .Where(i => i.Id == gametable.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.GameTables.Add(gametable);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(gametable).State = EntityState.Detached;
                throw;
            }

            OnAfterGameTableCreated(gametable);

            return gametable;
        }

        public async Task<Grandivydashboard.Models.App.GameTable> CancelGameTableChanges(Grandivydashboard.Models.App.GameTable item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnGameTableUpdated(Grandivydashboard.Models.App.GameTable item);
        partial void OnAfterGameTableUpdated(Grandivydashboard.Models.App.GameTable item);

        public async Task<Grandivydashboard.Models.App.GameTable> UpdateGameTable(Guid id, Grandivydashboard.Models.App.GameTable gametable)
        {
            OnGameTableUpdated(gametable);

            var itemToUpdate = Context.GameTables
                              .Where(i => i.Id == gametable.Id)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(gametable);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterGameTableUpdated(gametable);

            return gametable;
        }

        partial void OnGameTableDeleted(Grandivydashboard.Models.App.GameTable item);
        partial void OnAfterGameTableDeleted(Grandivydashboard.Models.App.GameTable item);

        public async Task<Grandivydashboard.Models.App.GameTable> DeleteGameTable(Guid id)
        {
            var itemToDelete = Context.GameTables
                              .Where(i => i.Id == id)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnGameTableDeleted(itemToDelete);


            Context.GameTables.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterGameTableDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportNotificationsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/notifications/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/notifications/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportNotificationsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/notifications/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/notifications/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnNotificationsRead(ref IQueryable<Grandivydashboard.Models.App.Notification> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.Notification>> GetNotifications(Query query = null)
        {
            var items = Context.Notifications.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnNotificationsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnNotificationGet(Grandivydashboard.Models.App.Notification item);
        partial void OnGetNotificationById(ref IQueryable<Grandivydashboard.Models.App.Notification> items);


        public async Task<Grandivydashboard.Models.App.Notification> GetNotificationById(Guid id)
        {
            var items = Context.Notifications
                              .AsNoTracking()
                              .Where(i => i.Id == id);

            items = items.Include(i => i.Player);

            OnGetNotificationById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnNotificationGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnNotificationCreated(Grandivydashboard.Models.App.Notification item);
        partial void OnAfterNotificationCreated(Grandivydashboard.Models.App.Notification item);

        public async Task<Grandivydashboard.Models.App.Notification> CreateNotification(Grandivydashboard.Models.App.Notification notification)
        {
            OnNotificationCreated(notification);

            var existingItem = Context.Notifications
                              .Where(i => i.Id == notification.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.Notifications.Add(notification);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(notification).State = EntityState.Detached;
                throw;
            }

            OnAfterNotificationCreated(notification);

            return notification;
        }

        public async Task<Grandivydashboard.Models.App.Notification> CancelNotificationChanges(Grandivydashboard.Models.App.Notification item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnNotificationUpdated(Grandivydashboard.Models.App.Notification item);
        partial void OnAfterNotificationUpdated(Grandivydashboard.Models.App.Notification item);

        public async Task<Grandivydashboard.Models.App.Notification> UpdateNotification(Guid id, Grandivydashboard.Models.App.Notification notification)
        {
            OnNotificationUpdated(notification);

            var itemToUpdate = Context.Notifications
                              .Where(i => i.Id == notification.Id)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(notification);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterNotificationUpdated(notification);

            return notification;
        }

        partial void OnNotificationDeleted(Grandivydashboard.Models.App.Notification item);
        partial void OnAfterNotificationDeleted(Grandivydashboard.Models.App.Notification item);

        public async Task<Grandivydashboard.Models.App.Notification> DeleteNotification(Guid id)
        {
            var itemToDelete = Context.Notifications
                              .Where(i => i.Id == id)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnNotificationDeleted(itemToDelete);


            Context.Notifications.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterNotificationDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportPlayerActivitiesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/playeractivities/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/playeractivities/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportPlayerActivitiesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/playeractivities/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/playeractivities/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnPlayerActivitiesRead(ref IQueryable<Grandivydashboard.Models.App.PlayerActivity> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.PlayerActivity>> GetPlayerActivities(Query query = null)
        {
            var items = Context.PlayerActivities.AsQueryable();

            items = items.Include(i => i.Player);

            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnPlayerActivitiesRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnPlayerActivityGet(Grandivydashboard.Models.App.PlayerActivity item);
        partial void OnGetPlayerActivityById(ref IQueryable<Grandivydashboard.Models.App.PlayerActivity> items);


        public async Task<Grandivydashboard.Models.App.PlayerActivity> GetPlayerActivityById(Guid id)
        {
            var items = Context.PlayerActivities
                              .AsNoTracking()
                              .Where(i => i.Id == id);

            items = items.Include(i => i.Player);

            OnGetPlayerActivityById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnPlayerActivityGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnPlayerActivityCreated(Grandivydashboard.Models.App.PlayerActivity item);
        partial void OnAfterPlayerActivityCreated(Grandivydashboard.Models.App.PlayerActivity item);

        public async Task<Grandivydashboard.Models.App.PlayerActivity> CreatePlayerActivity(Grandivydashboard.Models.App.PlayerActivity playeractivity)
        {
            OnPlayerActivityCreated(playeractivity);

            var existingItem = Context.PlayerActivities
                              .Where(i => i.Id == playeractivity.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.PlayerActivities.Add(playeractivity);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(playeractivity).State = EntityState.Detached;
                throw;
            }

            OnAfterPlayerActivityCreated(playeractivity);

            return playeractivity;
        }

        public async Task<Grandivydashboard.Models.App.PlayerActivity> CancelPlayerActivityChanges(Grandivydashboard.Models.App.PlayerActivity item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnPlayerActivityUpdated(Grandivydashboard.Models.App.PlayerActivity item);
        partial void OnAfterPlayerActivityUpdated(Grandivydashboard.Models.App.PlayerActivity item);

        public async Task<Grandivydashboard.Models.App.PlayerActivity> UpdatePlayerActivity(Guid id, Grandivydashboard.Models.App.PlayerActivity playeractivity)
        {
            OnPlayerActivityUpdated(playeractivity);

            var itemToUpdate = Context.PlayerActivities
                              .Where(i => i.Id == playeractivity.Id)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(playeractivity);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterPlayerActivityUpdated(playeractivity);

            return playeractivity;
        }

        partial void OnPlayerActivityDeleted(Grandivydashboard.Models.App.PlayerActivity item);
        partial void OnAfterPlayerActivityDeleted(Grandivydashboard.Models.App.PlayerActivity item);

        public async Task<Grandivydashboard.Models.App.PlayerActivity> DeletePlayerActivity(Guid id)
        {
            var itemToDelete = Context.PlayerActivities
                              .Where(i => i.Id == id)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnPlayerActivityDeleted(itemToDelete);


            Context.PlayerActivities.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterPlayerActivityDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportPlayerAnnouncementsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/playerannouncements/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/playerannouncements/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportPlayerAnnouncementsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/playerannouncements/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/playerannouncements/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnPlayerAnnouncementsRead(ref IQueryable<Grandivydashboard.Models.App.PlayerAnnouncement> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.PlayerAnnouncement>> GetPlayerAnnouncements(Query query = null)
        {
            var items = Context.PlayerAnnouncements.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnPlayerAnnouncementsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnPlayerAnnouncementGet(Grandivydashboard.Models.App.PlayerAnnouncement item);
        partial void OnGetPlayerAnnouncementByPlayerIdAndAnnouncementId(ref IQueryable<Grandivydashboard.Models.App.PlayerAnnouncement> items);


        public async Task<Grandivydashboard.Models.App.PlayerAnnouncement> GetPlayerAnnouncementByPlayerIdAndAnnouncementId(Guid playerid, Guid announcementid)
        {
            var items = Context.PlayerAnnouncements
                              .AsNoTracking()
                              .Where(i => i.PlayerId == playerid && i.AnnouncementId == announcementid);

            items = items.Include(i => i.Announcement);
            items = items.Include(i => i.Player);

            OnGetPlayerAnnouncementByPlayerIdAndAnnouncementId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnPlayerAnnouncementGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnPlayerAnnouncementCreated(Grandivydashboard.Models.App.PlayerAnnouncement item);
        partial void OnAfterPlayerAnnouncementCreated(Grandivydashboard.Models.App.PlayerAnnouncement item);

        public async Task<Grandivydashboard.Models.App.PlayerAnnouncement> CreatePlayerAnnouncement(Grandivydashboard.Models.App.PlayerAnnouncement playerannouncement)
        {
            OnPlayerAnnouncementCreated(playerannouncement);

            var existingItem = Context.PlayerAnnouncements
                              .Where(i => i.PlayerId == playerannouncement.PlayerId && i.AnnouncementId == playerannouncement.AnnouncementId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.PlayerAnnouncements.Add(playerannouncement);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(playerannouncement).State = EntityState.Detached;
                throw;
            }

            OnAfterPlayerAnnouncementCreated(playerannouncement);

            return playerannouncement;
        }

        public async Task<Grandivydashboard.Models.App.PlayerAnnouncement> CancelPlayerAnnouncementChanges(Grandivydashboard.Models.App.PlayerAnnouncement item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnPlayerAnnouncementUpdated(Grandivydashboard.Models.App.PlayerAnnouncement item);
        partial void OnAfterPlayerAnnouncementUpdated(Grandivydashboard.Models.App.PlayerAnnouncement item);

        public async Task<Grandivydashboard.Models.App.PlayerAnnouncement> UpdatePlayerAnnouncement(Guid playerid, Guid announcementid, Grandivydashboard.Models.App.PlayerAnnouncement playerannouncement)
        {
            OnPlayerAnnouncementUpdated(playerannouncement);

            var itemToUpdate = Context.PlayerAnnouncements
                              .Where(i => i.PlayerId == playerannouncement.PlayerId && i.AnnouncementId == playerannouncement.AnnouncementId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(playerannouncement);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterPlayerAnnouncementUpdated(playerannouncement);

            return playerannouncement;
        }

        partial void OnPlayerAnnouncementDeleted(Grandivydashboard.Models.App.PlayerAnnouncement item);
        partial void OnAfterPlayerAnnouncementDeleted(Grandivydashboard.Models.App.PlayerAnnouncement item);

        public async Task<Grandivydashboard.Models.App.PlayerAnnouncement> DeletePlayerAnnouncement(Guid playerid, Guid announcementid)
        {
            var itemToDelete = Context.PlayerAnnouncements
                              .Where(i => i.PlayerId == playerid && i.AnnouncementId == announcementid)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnPlayerAnnouncementDeleted(itemToDelete);


            Context.PlayerAnnouncements.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterPlayerAnnouncementDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportPlayerInvitationCodesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/playerinvitationcodes/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/playerinvitationcodes/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportPlayerInvitationCodesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/playerinvitationcodes/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/playerinvitationcodes/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnPlayerInvitationCodesRead(ref IQueryable<Grandivydashboard.Models.App.PlayerInvitationCode> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.PlayerInvitationCode>> GetPlayerInvitationCodes(Query query = null)
        {
            var items = Context.PlayerInvitationCodes.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnPlayerInvitationCodesRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnPlayerInvitationCodeGet(Grandivydashboard.Models.App.PlayerInvitationCode item);
        partial void OnGetPlayerInvitationCodeById(ref IQueryable<Grandivydashboard.Models.App.PlayerInvitationCode> items);


        public async Task<Grandivydashboard.Models.App.PlayerInvitationCode> GetPlayerInvitationCodeById(Guid id)
        {
            var items = Context.PlayerInvitationCodes
                              .AsNoTracking()
                              .Where(i => i.Id == id);


            OnGetPlayerInvitationCodeById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnPlayerInvitationCodeGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnPlayerInvitationCodeCreated(Grandivydashboard.Models.App.PlayerInvitationCode item);
        partial void OnAfterPlayerInvitationCodeCreated(Grandivydashboard.Models.App.PlayerInvitationCode item);

        public async Task<Grandivydashboard.Models.App.PlayerInvitationCode> CreatePlayerInvitationCode(Grandivydashboard.Models.App.PlayerInvitationCode playerinvitationcode)
        {
            OnPlayerInvitationCodeCreated(playerinvitationcode);

            var existingItem = Context.PlayerInvitationCodes
                              .Where(i => i.Id == playerinvitationcode.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.PlayerInvitationCodes.Add(playerinvitationcode);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(playerinvitationcode).State = EntityState.Detached;
                throw;
            }

            OnAfterPlayerInvitationCodeCreated(playerinvitationcode);

            return playerinvitationcode;
        }

        public async Task<Grandivydashboard.Models.App.PlayerInvitationCode> CancelPlayerInvitationCodeChanges(Grandivydashboard.Models.App.PlayerInvitationCode item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnPlayerInvitationCodeUpdated(Grandivydashboard.Models.App.PlayerInvitationCode item);
        partial void OnAfterPlayerInvitationCodeUpdated(Grandivydashboard.Models.App.PlayerInvitationCode item);

        public async Task<Grandivydashboard.Models.App.PlayerInvitationCode> UpdatePlayerInvitationCode(Guid id, Grandivydashboard.Models.App.PlayerInvitationCode playerinvitationcode)
        {
            OnPlayerInvitationCodeUpdated(playerinvitationcode);

            var itemToUpdate = Context.PlayerInvitationCodes
                              .Where(i => i.Id == playerinvitationcode.Id)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(playerinvitationcode);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterPlayerInvitationCodeUpdated(playerinvitationcode);

            return playerinvitationcode;
        }

        partial void OnPlayerInvitationCodeDeleted(Grandivydashboard.Models.App.PlayerInvitationCode item);
        partial void OnAfterPlayerInvitationCodeDeleted(Grandivydashboard.Models.App.PlayerInvitationCode item);

        public async Task<Grandivydashboard.Models.App.PlayerInvitationCode> DeletePlayerInvitationCode(Guid id)
        {
            var itemToDelete = Context.PlayerInvitationCodes
                              .Where(i => i.Id == id)
                              .Include(i => i.Players)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnPlayerInvitationCodeDeleted(itemToDelete);


            Context.PlayerInvitationCodes.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterPlayerInvitationCodeDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportPlayersToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/players/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/players/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportPlayersToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/players/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/players/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnPlayersRead(ref IQueryable<Grandivydashboard.Models.App.Player> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.Player>> GetPlayers(Query query = null)
        {
            var items = Context.Players.AsQueryable();

            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnPlayersRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnPlayerGet(Grandivydashboard.Models.App.Player item);
        partial void OnGetPlayerById(ref IQueryable<Grandivydashboard.Models.App.Player> items);


        public async Task<Grandivydashboard.Models.App.Player> GetPlayerById(Guid id)
        {
            var items = Context.Players
                              .AsNoTracking()
                              .Where(i => i.Id == id);

            items = items.Include(i => i.PlayerInvitationCode);

            OnGetPlayerById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnPlayerGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnPlayerCreated(Grandivydashboard.Models.App.Player item);
        partial void OnAfterPlayerCreated(Grandivydashboard.Models.App.Player item);

        public async Task<Grandivydashboard.Models.App.Player> CreatePlayer(Grandivydashboard.Models.App.Player player)
        {
            OnPlayerCreated(player);

            var existingItem = Context.Players
                              .Where(i => i.Id == player.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.Players.Add(player);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(player).State = EntityState.Detached;
                throw;
            }

            OnAfterPlayerCreated(player);

            return player;
        }

        public async Task<Grandivydashboard.Models.App.Player> CancelPlayerChanges(Grandivydashboard.Models.App.Player item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnPlayerUpdated(Grandivydashboard.Models.App.Player item);
        partial void OnAfterPlayerUpdated(Grandivydashboard.Models.App.Player item);

        public async Task<Grandivydashboard.Models.App.Player> UpdatePlayer(Guid id, Grandivydashboard.Models.App.Player player)
        {
            OnPlayerUpdated(player);

            var itemToUpdate = Context.Players
                              .Where(i => i.Id == player.Id)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(player);
            entryToUpdate.State = EntityState.Modified;

            Context.Entry(itemToUpdate).Property(x => x.CreatedAt).IsModified = false;
            Context.Entry(itemToUpdate).Property(x => x.LastLoginAt).IsModified = false;
            Context.Entry(itemToUpdate).Property(x => x.LockoutEnd).IsModified = false;

            Context.SaveChanges();

            OnAfterPlayerUpdated(player);

            return player;
        }

        partial void OnPlayerDeleted(Grandivydashboard.Models.App.Player item);
        partial void OnAfterPlayerDeleted(Grandivydashboard.Models.App.Player item);

        public async Task<Grandivydashboard.Models.App.Player> DeletePlayer(Guid id)
        {
            var itemToDelete = Context.Players
                              .Where(i => i.Id == id)
                              .Include(i => i.Bets)
                              .Include(i => i.Notifications)
                              .Include(i => i.PlayerActivities)
                              .Include(i => i.Transactions)
                              .Include(i => i.Wallet)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnPlayerDeleted(itemToDelete);


            Context.Players.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterPlayerDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportRoomsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/rooms/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/rooms/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportRoomsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/rooms/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/rooms/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnRoomsRead(ref IQueryable<Grandivydashboard.Models.App.Room> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.Room>> GetRooms(Query query = null)
        {
            var items = Context.Rooms.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnRoomsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnRoomGet(Grandivydashboard.Models.App.Room item);
        partial void OnGetRoomById(ref IQueryable<Grandivydashboard.Models.App.Room> items);


        public async Task<Grandivydashboard.Models.App.Room> GetRoomById(Guid id)
        {
            var items = Context.Rooms
                              .AsNoTracking()
                              .Where(i => i.Id == id);

            items = items.Include(i => i.Game);

            OnGetRoomById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnRoomGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnRoomCreated(Grandivydashboard.Models.App.Room item);
        partial void OnAfterRoomCreated(Grandivydashboard.Models.App.Room item);

        public async Task<Grandivydashboard.Models.App.Room> CreateRoom(Grandivydashboard.Models.App.Room room)
        {
            OnRoomCreated(room);

            var existingItem = Context.Rooms
                              .Where(i => i.Id == room.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.Rooms.Add(room);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(room).State = EntityState.Detached;
                throw;
            }

            OnAfterRoomCreated(room);

            return room;
        }

        public async Task<Grandivydashboard.Models.App.Room> CancelRoomChanges(Grandivydashboard.Models.App.Room item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnRoomUpdated(Grandivydashboard.Models.App.Room item);
        partial void OnAfterRoomUpdated(Grandivydashboard.Models.App.Room item);

        public async Task<Grandivydashboard.Models.App.Room> UpdateRoom(Guid id, Grandivydashboard.Models.App.Room room)
        {
            OnRoomUpdated(room);

            var itemToUpdate = Context.Rooms
                              .Where(i => i.Id == room.Id)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(room);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterRoomUpdated(room);

            return room;
        }

        partial void OnRoomDeleted(Grandivydashboard.Models.App.Room item);
        partial void OnAfterRoomDeleted(Grandivydashboard.Models.App.Room item);

        public async Task<Grandivydashboard.Models.App.Room> DeleteRoom(Guid id)
        {
            var itemToDelete = Context.Rooms
                              .Where(i => i.Id == id)
                              .Include(i => i.SubRooms)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnRoomDeleted(itemToDelete);


            Context.Rooms.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterRoomDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportSettingsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/settings/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/settings/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportSettingsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/settings/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/settings/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnSettingsRead(ref IQueryable<Grandivydashboard.Models.App.Setting> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.Setting>> GetSettings(Query query = null)
        {
            var items = Context.Settings.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnSettingsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnSettingGet(Grandivydashboard.Models.App.Setting item);
        partial void OnGetSettingById(ref IQueryable<Grandivydashboard.Models.App.Setting> items);


        public async Task<Grandivydashboard.Models.App.Setting> GetSettingById(Guid id)
        {
            var items = Context.Settings
                              .AsNoTracking()
                              .Where(i => i.Id == id);


            OnGetSettingById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnSettingGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnSettingCreated(Grandivydashboard.Models.App.Setting item);
        partial void OnAfterSettingCreated(Grandivydashboard.Models.App.Setting item);

        public async Task<Grandivydashboard.Models.App.Setting> CreateSetting(Grandivydashboard.Models.App.Setting setting)
        {
            OnSettingCreated(setting);

            var existingItem = Context.Settings
                              .Where(i => i.Id == setting.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.Settings.Add(setting);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(setting).State = EntityState.Detached;
                throw;
            }

            OnAfterSettingCreated(setting);

            return setting;
        }

        public async Task<Grandivydashboard.Models.App.Setting> CancelSettingChanges(Grandivydashboard.Models.App.Setting item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnSettingUpdated(Grandivydashboard.Models.App.Setting item);
        partial void OnAfterSettingUpdated(Grandivydashboard.Models.App.Setting item);

        public async Task<Grandivydashboard.Models.App.Setting> UpdateSetting(Guid id, Grandivydashboard.Models.App.Setting setting)
        {
            OnSettingUpdated(setting);

            var itemToUpdate = Context.Settings
                              .Where(i => i.Id == setting.Id)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(setting);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterSettingUpdated(setting);

            return setting;
        }

        partial void OnSettingDeleted(Grandivydashboard.Models.App.Setting item);
        partial void OnAfterSettingDeleted(Grandivydashboard.Models.App.Setting item);

        public async Task<Grandivydashboard.Models.App.Setting> DeleteSetting(Guid id)
        {
            var itemToDelete = Context.Settings
                              .Where(i => i.Id == id)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnSettingDeleted(itemToDelete);


            Context.Settings.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterSettingDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportSubRoomsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/subrooms/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/subrooms/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportSubRoomsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/subrooms/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/subrooms/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnSubRoomsRead(ref IQueryable<Grandivydashboard.Models.App.SubRoom> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.SubRoom>> GetSubRooms(Query query = null)
        {
            var items = Context.SubRooms.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnSubRoomsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnSubRoomGet(Grandivydashboard.Models.App.SubRoom item);
        partial void OnGetSubRoomById(ref IQueryable<Grandivydashboard.Models.App.SubRoom> items);


        public async Task<Grandivydashboard.Models.App.SubRoom> GetSubRoomById(Guid id)
        {
            var items = Context.SubRooms
                              .AsNoTracking()
                              .Where(i => i.Id == id);

            items = items.Include(i => i.Room);

            OnGetSubRoomById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnSubRoomGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnSubRoomCreated(Grandivydashboard.Models.App.SubRoom item);
        partial void OnAfterSubRoomCreated(Grandivydashboard.Models.App.SubRoom item);

        public async Task<Grandivydashboard.Models.App.SubRoom> CreateSubRoom(Grandivydashboard.Models.App.SubRoom subroom)
        {
            OnSubRoomCreated(subroom);

            var existingItem = Context.SubRooms
                              .Where(i => i.Id == subroom.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.SubRooms.Add(subroom);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(subroom).State = EntityState.Detached;
                throw;
            }

            OnAfterSubRoomCreated(subroom);

            return subroom;
        }

        public async Task<Grandivydashboard.Models.App.SubRoom> CancelSubRoomChanges(Grandivydashboard.Models.App.SubRoom item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnSubRoomUpdated(Grandivydashboard.Models.App.SubRoom item);
        partial void OnAfterSubRoomUpdated(Grandivydashboard.Models.App.SubRoom item);

        public async Task<Grandivydashboard.Models.App.SubRoom> UpdateSubRoom(Guid id, Grandivydashboard.Models.App.SubRoom subroom)
        {
            OnSubRoomUpdated(subroom);

            var itemToUpdate = Context.SubRooms
                              .Where(i => i.Id == subroom.Id)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(subroom);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterSubRoomUpdated(subroom);

            return subroom;
        }

        partial void OnSubRoomDeleted(Grandivydashboard.Models.App.SubRoom item);
        partial void OnAfterSubRoomDeleted(Grandivydashboard.Models.App.SubRoom item);

        public async Task<Grandivydashboard.Models.App.SubRoom> DeleteSubRoom(Guid id)
        {
            var itemToDelete = Context.SubRooms
                              .Where(i => i.Id == id)
                              .Include(i => i.GameTables)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnSubRoomDeleted(itemToDelete);


            Context.SubRooms.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterSubRoomDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportTransactionsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/transactions/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/transactions/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportTransactionsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/transactions/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/transactions/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnTransactionsRead(ref IQueryable<Grandivydashboard.Models.App.Transaction> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.Transaction>> GetTransactions(Query query = null)
        {
            var items = Context.Transactions.AsQueryable();

            items = items.Include(i => i.Player);

            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnTransactionsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnTransactionGet(Grandivydashboard.Models.App.Transaction item);
        partial void OnGetTransactionById(ref IQueryable<Grandivydashboard.Models.App.Transaction> items);


        public async Task<Grandivydashboard.Models.App.Transaction> GetTransactionById(Guid id)
        {
            var items = Context.Transactions
                              .AsNoTracking()
                              .Where(i => i.Id == id);

            items = items.Include(i => i.Player);

            OnGetTransactionById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnTransactionGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnTransactionCreated(Grandivydashboard.Models.App.Transaction item);
        partial void OnAfterTransactionCreated(Grandivydashboard.Models.App.Transaction item);

        public async Task<Grandivydashboard.Models.App.Transaction> CreateTransaction(Grandivydashboard.Models.App.Transaction transaction)
        {
            OnTransactionCreated(transaction);

            var existingItem = Context.Transactions
                              .Where(i => i.Id == transaction.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.Transactions.Add(transaction);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(transaction).State = EntityState.Detached;
                throw;
            }

            OnAfterTransactionCreated(transaction);

            return transaction;
        }

        public async Task<Grandivydashboard.Models.App.Transaction> CancelTransactionChanges(Grandivydashboard.Models.App.Transaction item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnTransactionUpdated(Grandivydashboard.Models.App.Transaction item);
        partial void OnAfterTransactionUpdated(Grandivydashboard.Models.App.Transaction item);

        public async Task<Grandivydashboard.Models.App.Transaction> UpdateTransaction(Guid id, Grandivydashboard.Models.App.Transaction transaction)
        {
            var exists = await Context.Transactions.AnyAsync(t => t.Id == id);
            if (!exists)
            {
                throw new Exception("Transaction not found.");
            }

            // Ensure the correct ID and update timestamp
            transaction.Id = id;
            // Ensure DateTime values are UTC
            transaction.TransactionTime = DateTime.SpecifyKind(transaction.TransactionTime, DateTimeKind.Utc);
            if (transaction.UpdatedAt.HasValue)
            {
                transaction.UpdatedAt = DateTime.SpecifyKind(transaction.UpdatedAt.Value, DateTimeKind.Utc);
            }


            Context.Update(transaction);
            Context.SaveChanges();

            return transaction;
        }
        public async Task<Grandivydashboard.Models.App.Transaction> UpdateTransactionWithTime(Guid id, Grandivydashboard.Models.App.Transaction transaction)
        {
            OnTransactionUpdated(transaction);

            var itemToUpdate = await Context.Transactions
                                .FirstOrDefaultAsync(i => i.Id == id); // Remove AsNoTracking()

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            // Ensure TransactionTime is set to UTC before saving
            transaction.TransactionTime = DateTime.UtcNow;

            // Attach transaction to the context and mark it as modified
            Context.Entry(itemToUpdate).CurrentValues.SetValues(transaction);

            await Context.SaveChangesAsync(); // Await SaveChanges

            OnAfterTransactionUpdated(transaction);

            return transaction;
        }


        partial void OnTransactionDeleted(Grandivydashboard.Models.App.Transaction item);
        partial void OnAfterTransactionDeleted(Grandivydashboard.Models.App.Transaction item);

        public async Task<Grandivydashboard.Models.App.Transaction> DeleteTransaction(Guid id)
        {
            var itemToDelete = Context.Transactions
                              .Where(i => i.Id == id)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnTransactionDeleted(itemToDelete);


            Context.Transactions.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterTransactionDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportWalletsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/wallets/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/wallets/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportWalletsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/wallets/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/wallets/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnWalletsRead(ref IQueryable<Grandivydashboard.Models.App.Wallet> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.Wallet>> GetWallets(Query query = null)
        {
            var items = Context.Wallets.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnWalletsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnWalletGet(Grandivydashboard.Models.App.Wallet item);
        partial void OnGetWalletById(ref IQueryable<Grandivydashboard.Models.App.Wallet> items);


        public async Task<Grandivydashboard.Models.App.Wallet> GetWalletById(Guid id)
        {
            var items = Context.Wallets
                              .AsNoTracking()
                              .Where(i => i.Id == id);

            items = items.Include(i => i.Player);

            OnGetWalletById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnWalletGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnWalletCreated(Grandivydashboard.Models.App.Wallet item);
        partial void OnAfterWalletCreated(Grandivydashboard.Models.App.Wallet item);

        public async Task<Grandivydashboard.Models.App.Wallet> CreateWallet(Grandivydashboard.Models.App.Wallet wallet)
        {
            OnWalletCreated(wallet);

            var existingItem = Context.Wallets
                              .Where(i => i.Id == wallet.Id)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.Wallets.Add(wallet);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(wallet).State = EntityState.Detached;
                throw;
            }

            OnAfterWalletCreated(wallet);

            return wallet;
        }

        public async Task<Grandivydashboard.Models.App.Wallet> CancelWalletChanges(Grandivydashboard.Models.App.Wallet item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        // partial void OnWalletUpdated(Grandivydashboard.Models.App.Wallet item);
        // partial void OnAfterWalletUpdated(Grandivydashboard.Models.App.Wallet item);

        // public async Task<Grandivydashboard.Models.App.Wallet> UpdateWallet(Guid id, Grandivydashboard.Models.App.Wallet wallet)
        // {
        //     OnWalletUpdated(wallet);

        //     var itemToUpdate = Context.Wallets
        //                       .Where(i => i.Id == wallet.Id)
        //                       .FirstOrDefault();

        //     if (itemToUpdate == null)
        //     {
        //         throw new Exception("Item no longer available");
        //     }

        //     var entryToUpdate = Context.Entry(itemToUpdate);
        //     entryToUpdate.CurrentValues.SetValues(wallet);
        //     entryToUpdate.State = EntityState.Modified;

        //     Context.SaveChanges();

        //     OnAfterWalletUpdated(wallet);

        //     return wallet;
        // }

        partial void OnWalletDeleted(Grandivydashboard.Models.App.Wallet item);
        partial void OnAfterWalletDeleted(Grandivydashboard.Models.App.Wallet item);

        public async Task<Grandivydashboard.Models.App.Wallet> DeleteWallet(Guid id)
        {
            var itemToDelete = Context.Wallets
                              .Where(i => i.Id == id)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnWalletDeleted(itemToDelete);


            Context.Wallets.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterWalletDeleted(itemToDelete);

            return itemToDelete;
        }

        public async Task ExportRoundsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/rounds/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/Rounds/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportRoundsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/app/rounds/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/app/Rounds/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnRoundsRead(ref IQueryable<Grandivydashboard.Models.App.Round> items);

        public async Task<IQueryable<Grandivydashboard.Models.App.Round>> GetRounds(Query query = null)
        {
            var items = Context.Rounds.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach (var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnRoundsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnRoundGet(Grandivydashboard.Models.App.Round item);
        partial void OnGetRoundById(ref IQueryable<Grandivydashboard.Models.App.Round> items);

        public async Task<Grandivydashboard.Models.App.Round> GetRoundById(Guid id)
        {
            var items = Context.Rounds
                              .AsNoTracking()
                              .Where(i => i.Id == id);


            OnGetRoundById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnRoundGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnRoundCreated(Grandivydashboard.Models.App.Round item);
        partial void OnAfterRoundCreated(Grandivydashboard.Models.App.Round item);

        public async Task<Grandivydashboard.Models.App.Round> CreateRound(Grandivydashboard.Models.App.Round rounds)
        {
            OnRoundCreated(rounds);

            var existingItem = Context.Rounds
                              .Where(i => i.Id == rounds.Id && i.StartTime == rounds.StartTime)
                              .FirstOrDefault();

            if (existingItem != null)
            {
                throw new Exception("Item already available");
            }

            try
            {
                Context.Rounds.Add(rounds);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(rounds).State = EntityState.Detached;
                throw;
            }

            OnAfterRoundCreated(rounds);

            return rounds;
        }

        public async Task<Grandivydashboard.Models.App.Round> CancelRoundChanges(Grandivydashboard.Models.App.Round item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
                entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
                entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnRoundUpdated(Grandivydashboard.Models.App.Round item);
        partial void OnAfterRoundUpdated(Grandivydashboard.Models.App.Round item);

        public async Task<Grandivydashboard.Models.App.Round> UpdateRound(Guid id, Grandivydashboard.Models.App.Round Rounds)
        {
            OnRoundUpdated(Rounds);

            var itemToUpdate = Context.Rounds
                              .Where(i => i.Id == Rounds.Id)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(Rounds);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterRoundUpdated(Rounds);

            return Rounds;
        }

        partial void OnRoundDeleted(Grandivydashboard.Models.App.Round item);
        partial void OnAfterRoundDeleted(Grandivydashboard.Models.App.Round item);

        public async Task<Grandivydashboard.Models.App.Round> DeleteRound(Guid id, DateTime starttime)
        {
            var itemToDelete = Context.Rounds
                              .Where(i => i.Id == id && i.StartTime == starttime)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnRoundDeleted(itemToDelete);


            Context.Rounds.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterRoundDeleted(itemToDelete);

            return itemToDelete;
        }
    }
}