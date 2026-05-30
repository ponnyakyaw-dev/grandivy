using System.Data;
using System.Linq.Dynamic.Core;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Radzen;
using Grandivydashboard.Data;
using Grandivydashboard.Models.App;

namespace Grandivydashboard
{
    public partial class AppDbService : AppService
    {
        // No need to redeclare Context property - it's inherited from base class

        // Remove redundant field declarations that shadow base class fields

        public AppDbService(ApplicationContext context, NavigationManager navigationManager)
            : base(context, navigationManager)
        {
            // No need to assign fields already handled by base constructor
        }

        public void Reset() => Context.ChangeTracker.Entries().Where(e => e.Entity != null).ToList().ForEach(e => e.State = EntityState.Detached);

        public async Task<int> GetTotalPlayerCount()
        {
            return await Context.Players.CountAsync();
        }

        public async Task<int> GetTotalBetCountLast7Days()
        {
            var endDate = DateTime.UtcNow; // Current time including hours/minutes
            var startDate = endDate.AddDays(-7);

            var totalBetCountLast7Days = await Context.Bets
                .Where(b => b.Round.DrawTime >= startDate && b.Round.DrawTime <= endDate)
                .CountAsync();

            return totalBetCountLast7Days;
        }

        public async Task<int> GetTotalGameCount()
        {
            return await Context.Games.CountAsync();
        }

        public new async Task<IQueryable<Grandivydashboard.Models.App.Bet>> GetBets(Query query = null)
        {
            var items = Context.Bets.AsQueryable();

            items = items.Include(i => i.Round);
            items = items.Include(i => i.Player);
            items = items.Include(i => i.Round)
                    .ThenInclude(r => r.Room)
                        .ThenInclude(room => room.SubRooms)
                            .ThenInclude(room => room.GameTables)
                            .AsSplitQuery();
            //items = items.Include(i => i.BetViews);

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

        partial void OnBetsRead(ref IQueryable<Grandivydashboard.Models.App.Bet> items);

        partial void OnBetGet(Grandivydashboard.Models.App.Bet item);
        partial void OnGetBetById(ref IQueryable<Grandivydashboard.Models.App.Bet> items);

        public new async Task<Grandivydashboard.Models.App.Bet> GetBetById(Guid id)
        {
            var items = Context.Bets
                              .AsNoTracking()
                              .Where(i => i.Id == id);

            items = items.Include(i => i.Round).ThenInclude(i => i.Room);
            items = items.Include(i => i.Player);

            OnGetBetById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnBetGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        public new async Task<IQueryable<Grandivydashboard.Models.App.Round>> GetRounds(Query query = null)
        {
            var items = Context.Rounds.AsQueryable();

            items = items.Include(i => i.Room).ThenInclude(r => r.Game);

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

        partial void OnRoundsRead(ref IQueryable<Grandivydashboard.Models.App.Round> items);

        public async Task<bool> UpdateNotificationIsViewed(Guid id)
        {
            var itemToUpdate = Context.Notifications
                              .Where(i => i.Id == id)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
                throw new Exception("Item no longer available");
            }

            itemToUpdate.IsViewed = true;

            Context.SaveChanges();

            return true;
        }

        public new async Task<Grandivydashboard.Models.App.Player> DeletePlayer(Guid id)
        {
            var itemToDelete = Context.Players
                              .Where(i => i.Id == id)
                              .Include(i => i.Bets)
                              .Include(i => i.Transactions)
                              .Include(i => i.PlayerActivities)
                              .Include(i => i.Wallet)
                              .Include(i => i.Notifications)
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

        partial void OnPlayerDeleted(Grandivydashboard.Models.App.Player item);
        partial void OnAfterPlayerDeleted(Grandivydashboard.Models.App.Player item);

        public new async Task<Grandivydashboard.Models.App.Transaction> GetTransactionById(Guid id)
        {
            var items = Context.Transactions
                              .AsNoTracking()
                              .Where(i => i.Id == id);

            items = items.Include(i => i.Player)
                         .ThenInclude(p => p.Wallet);

            OnGetTransactionById(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnTransactionGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnTransactionGet(Grandivydashboard.Models.App.Transaction item);
        partial void OnGetTransactionById(ref IQueryable<Grandivydashboard.Models.App.Transaction> items);

        public new async Task<Grandivydashboard.Models.App.Wallet> CreateWallet(Grandivydashboard.Models.App.Wallet wallet)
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
                wallet.CreatedAt = DateTime.UtcNow;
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

        partial void OnWalletCreated(Grandivydashboard.Models.App.Wallet item);
        partial void OnAfterWalletCreated(Grandivydashboard.Models.App.Wallet item);

        public async Task<Grandivydashboard.Models.App.Wallet> UpdateWallet(Guid id, Grandivydashboard.Models.App.Wallet wallet)
        {
            var original = await Context.Wallets
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.Id == id);

            if (original == null)
                throw new Exception("Wallet not found");

            wallet.CreatedAt = original.CreatedAt.ToUniversalTime();
            wallet.Id = id; // ensure correct ID

            // Attach and mark the entity as modified
            Context.Entry(wallet).State = EntityState.Modified;

            await Context.SaveChangesAsync();
            return wallet;
        }


        public async Task<Grandivydashboard.Models.App.Wallet> UpdateWalletWithTransaction(Guid playerId, decimal amount, DateTime transactionTime)
        {
            var existingWallet = Context.Wallets
                                        .FirstOrDefault(i => i.PlayerId == playerId);

            if (existingWallet == null)
            {
                throw new Exception("Item no longer available");
            }

            existingWallet.Balance += amount;
            // Ensure CreatedAt is not modified
            Context.Entry(existingWallet).Property(x => x.CreatedAt).IsModified = false;
            Context.SaveChanges();
            return existingWallet;
        }

        public async Task<Grandivydashboard.Models.App.Wallet> GetWalletByPlayerId(Guid playerId)
        {
            var wallet = Context.Wallets.FirstOrDefault(w => w.PlayerId == playerId);
            return await Task.FromResult(wallet);
        }

        partial void OnWalletUpdated(Grandivydashboard.Models.App.Wallet item);
        partial void OnAfterWalletUpdated(Grandivydashboard.Models.App.Wallet item);

        public async Task<Grandivydashboard.Models.App.Transaction> GetTransactionByBetId(Guid id)
        {
            var items = Context.Transactions
                              .AsNoTracking()
                              .Include(i => i.Player)
                                .ThenInclude(i => i.Wallet)
                              .Where(i => i.RelateId == id);

            items = items.Include(i => i.Player);

            var itemToReturn = items.FirstOrDefault();

            OnTransactionGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnGameTablesRead(ref IQueryable<Grandivydashboard.Models.App.GameTable> items);

        public async Task<Grandivydashboard.Models.App.Round> DeleteRound(Guid id)
        {
            var itemToDelete = Context.Rounds
                              .Where(i => i.Id == id)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
                throw new Exception("Item no longer available");
            }

            OnRoundsDeleted(itemToDelete);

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

            OnAfterRoundsDeleted(itemToDelete);

            return itemToDelete;
        }

        partial void OnRoundsDeleted(Grandivydashboard.Models.App.Round item);
        partial void OnAfterRoundsDeleted(Grandivydashboard.Models.App.Round item);

        public new async Task<IQueryable<Grandivydashboard.Models.App.GameTable>> GetGameTables(Query query = null)
        {
            var items = Context.GameTables.AsQueryable();

            items = items.Include(i => i.SubRoom).ThenInclude(i => i.Room);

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

        public async Task<bool> UpdateGameTableOrder(List<GameTableOrder> gameTableOrders)
        {
            foreach (var gameTableOrder in gameTableOrders)
            {
                var gameTable = Context.GameTables.Where(i => i.Id == gameTableOrder.Id).FirstOrDefault();

                if (gameTable == null)
                {
                    throw new Exception("Item no longer available");
                }
                // Update existing wallet balance
                gameTable.Sort = gameTableOrder.Order;
                Context.Entry(gameTable).State = EntityState.Modified;
            }
            Context.SaveChanges();
            return true;
        }

        public async Task<bool> UpdateSubRoomOrder(List<SubRoomOrder> subRoomsOrders)
        {
            foreach (var subRoomsOrder in subRoomsOrders)
            {
                var subRoom = Context.SubRooms.Where(i => i.Id == subRoomsOrder.Id).FirstOrDefault();

                if (subRoom == null)
                {
                    throw new Exception("Item no longer available");
                }
                // Update existing wallet balance
                subRoom.Sort = subRoomsOrder.Order;
                Context.Entry(subRoom).State = EntityState.Modified;
            }
            Context.SaveChanges();
            return true;
        }

        public async Task<List<Grandivydashboard.Models.App.BetViewViewModel>> GetBetViewsByBetId(Guid id)
        {
            var items = Context.BetViews
                            .AsNoTracking()
                            .Where(i => i.BetId == id)
                            .Select(i => new Grandivydashboard.Models.App.BetViewViewModel
                            {
                                ViewAt = i.CreatedAt,
                            });

            return await Task.FromResult(items.ToList());
        }

        public async Task ProcessTransactionAsync(Guid transactionId, TransactionStatus action, TransactionType type)
        {
            // Use a cancellation token with a timeout to prevent indefinite hanging
            var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(30)); // Timeout after 30 seconds
            var cancellationToken = cancellationTokenSource.Token;

            try
            {
                // Start transaction with explicit isolation level
                using var dbTransaction = await Context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.ReadCommitted, // Less restrictive isolation level
                    cancellationToken);

                // Enable detailed logging for diagnostic purposes
                Context.Database.SetCommandTimeout(TimeSpan.FromSeconds(30)); // Set command timeout

                var transaction = await Context.Transactions
                    .Include(t => t.Player)
                    .ThenInclude(p => p.Wallet)
                    .FirstOrDefaultAsync(t => t.Id == transactionId && t.Status == TransactionStatus.Pending,
                        cancellationToken);

                if (transaction == null)
                    throw new Exception("Transaction not found.");

                var wallet = transaction.Player.Wallet;

                if (wallet == null)
                {
                    // Handle null wallet case
                    transaction.Status = TransactionStatus.Failure;
                    transaction.TransactionTime = DateTime.UtcNow;
                    transaction.UpdatedAt = DateTime.UtcNow;

                    // Use normal property tracking instead of extension method for now
                    Context.Entry(transaction).State = EntityState.Modified;
                    Context.Entry(transaction).Property(t => t.Status).IsModified = true;
                    Context.Entry(transaction).Property(t => t.TransactionTime).IsModified = true;
                    Context.Entry(transaction).Property(t => t.UpdatedAt).IsModified = true;

                    try
                    {
                        // Wrap in try-catch to get detailed exception info
                        var rowsAffected = await Context.SaveChangesAsync(cancellationToken);
                        Console.WriteLine($"SaveChangesAsync successful: {rowsAffected} rows affected");

                        await dbTransaction.CommitAsync(cancellationToken);
                        Console.WriteLine("Transaction committed successfully");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Exception during SaveChanges/Commit: {ex.Message}");
                        Console.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                        throw; // Re-throw to preserve original exception
                    }
                    return;
                }

                // Handle transaction processing based on type and action
                if (type == TransactionType.Withdrawal)
                {
                    if (action == TransactionStatus.Success)
                    {
                        transaction.Status = TransactionStatus.Success;
                        transaction.TransactionTime = DateTime.UtcNow;
                    }
                    else if (action == TransactionStatus.Reject)
                    {
                        transaction.Status = TransactionStatus.Reject;
                        transaction.TransactionTime = DateTime.UtcNow;

                        // Update wallet balance (refund)
                        wallet.Balance += transaction.Amount;

                        // Direct property modification
                        Context.Entry(wallet).State = EntityState.Modified;
                        Context.Entry(wallet).Property(w => w.Balance).IsModified = true;
                        Context.Entry(wallet).Property(w => w.CreatedAt).IsModified = false;
                    }
                }
                else if (type == TransactionType.Deposit)
                {
                    if (action == TransactionStatus.Success)
                    {
                        transaction.Status = TransactionStatus.Success;
                        transaction.TransactionTime = DateTime.UtcNow;

                        // Add deposit amount to wallet
                        wallet.Balance += transaction.Amount;

                        // Direct property modification
                        Context.Entry(wallet).State = EntityState.Modified;
                        Context.Entry(wallet).Property(w => w.Balance).IsModified = true;
                        Context.Entry(wallet).Property(w => w.CreatedAt).IsModified = false;
                    }
                    else if (action == TransactionStatus.Reject)
                    {
                        transaction.Status = TransactionStatus.Reject;
                        transaction.TransactionTime = DateTime.UtcNow;
                    }
                }

                // Update transaction
                transaction.UpdatedAt = DateTime.UtcNow;

                // Direct property modification
                Context.Entry(transaction).State = EntityState.Modified;
                Context.Entry(transaction).Property(t => t.Status).IsModified = true;
                Context.Entry(transaction).Property(t => t.TransactionTime).IsModified = true;
                Context.Entry(transaction).Property(t => t.UpdatedAt).IsModified = true;

                try
                {
                    // Log the SQL that will be executed (if you have logging configured)
                    var rowsAffected = await Context.SaveChangesAsync(cancellationToken);
                    Console.WriteLine($"SaveChangesAsync successful: {rowsAffected} rows affected");

                    await dbTransaction.CommitAsync(cancellationToken);
                    Console.WriteLine("Transaction committed successfully");
                }
                catch (DbUpdateConcurrencyException concurrencyEx)
                {
                    // Console.WriteLine("Concurrency conflict detected.");
                    // foreach (var entry in concurrencyEx.Entries)
                    // {
                    //     Console.WriteLine($"Entity: {entry.Entity.GetType().Name}, State: {entry.State}");
                    // }
                    await dbTransaction.RollbackAsync(cancellationToken);
                    throw;
                }
                catch (DbUpdateException dbEx)
                {
                    // Console.WriteLine($"Database update error: {dbEx.Message}");
                    // Console.WriteLine($"Inner exception: {dbEx.InnerException?.Message}");
                    await dbTransaction.RollbackAsync(cancellationToken);
                    throw;
                }
                catch (Exception ex)
                {
                    // Console.WriteLine($"General exception: {ex.Message}");
                    // Console.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                    await dbTransaction.RollbackAsync(cancellationToken);
                    throw;
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation timed out after 30 seconds");
                throw new TimeoutException("Database operation timed out after 30 seconds");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unhandled exception: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
            finally
            {
                cancellationTokenSource.Dispose();
            }
        }

        public async Task<int> GetBetsCount()
        {
            return await Context.Bets.CountAsync();
        }

    }
}