using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Grandivydashboard.Models.App;

namespace Grandivydashboard.Data
{
  public partial class ApplicationContext : DbContext
  {
    public ApplicationContext()
    {
    }

    public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
    {
    }

    partial void OnModelBuilding(ModelBuilder builder);

    protected override void OnModelCreating(ModelBuilder builder)
    {
      base.OnModelCreating(builder);

      // Configure all DateTime properties to use UTC
      foreach (var entityType in builder.Model.GetEntityTypes())
      {
        foreach (var property in entityType.GetProperties())
        {
          if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
          {
            // Configure PostgreSQL timestamp with time zone
            property.SetColumnType("timestamp with time zone");
          }
        }
      }

      builder.Entity<Grandivydashboard.Models.App.Round>().HasKey(table => new
      {
        table.Id,
        table.StartTime
      });

      builder.Entity<Grandivydashboard.Models.App.Transaction>()
        .Property(p => p.UpdatedAt)
        .HasDefaultValueSql(@"CURRENT_TIMESTAMP");

      builder.Entity<Grandivydashboard.Models.App.Bet>()
        .HasOne(i => i.Round)
        .WithMany(i => i.Bets)
        .HasForeignKey(i => i.RoundId)
        .HasPrincipalKey(i => i.Id)
        .HasConstraintName("FK_Bets_Rounds_RoundId");

      builder.Entity<Grandivydashboard.Models.App.Bet>()
        .HasOne(i => i.Player)
        .WithMany(i => i.Bets)
        .HasForeignKey(i => i.PlayerId)
        .HasPrincipalKey(i => i.Id);

      // Configure the relationship from Bet to SubRoom.
      // A Bet has one SubRoom.
      builder.Entity<Grandivydashboard.Models.App.Bet>()
        .HasOne(b => b.SubRoom)
        .WithMany(s => s.Bets) // The SubRoom has many Bets.
        .HasForeignKey(b => b.SubRoomId); // The foreign key is on the Bet entity.

      builder.Entity<Grandivydashboard.Models.App.Bet>()
        .HasMany(b => b.BetViews)
        .WithOne(p => p.Bet)
        .HasForeignKey(b => b.BetId)
        .HasPrincipalKey(i => i.Id);

      builder.Entity<Grandivydashboard.Models.App.BetView>()
        .HasOne(i => i.Bet)
        .WithMany(i => i.BetViews)
        .HasForeignKey(i => i.BetId)
        .HasPrincipalKey(i => i.Id);

      builder.Entity<Grandivydashboard.Models.App.Round>()
        .HasOne(i => i.Room)
        .WithMany(i => i.Rounds)
        .HasForeignKey(i => i.RoomId)
        .HasPrincipalKey(i => i.Id);

      builder.Entity<Grandivydashboard.Models.App.GameTable>()
        .HasOne(i => i.SubRoom)
        .WithMany(i => i.GameTables)
        .HasForeignKey(i => i.SubRoomId)
        .HasPrincipalKey(i => i.Id);

      builder.Entity<Grandivydashboard.Models.App.Notification>()
        .HasOne(i => i.Player)
        .WithMany(i => i.Notifications)
        .HasForeignKey(i => i.PlayerId)
        .HasPrincipalKey(i => i.Id);

      builder.Entity<Grandivydashboard.Models.App.PlayerActivity>()
        .HasOne(i => i.Player)
        .WithMany(i => i.PlayerActivities)
        .HasForeignKey(i => i.PlayerId)
        .HasPrincipalKey(i => i.Id);

      builder.Entity<Grandivydashboard.Models.App.Player>()
        .HasOne(i => i.PlayerInvitationCode)
        .WithMany(i => i.Players)
        .HasForeignKey(i => i.InvitationId)
        .HasPrincipalKey(i => i.Id);

      builder.Entity<Grandivydashboard.Models.App.Room>()
        .HasOne(i => i.Game)
        .WithMany(i => i.Rooms)
        .HasForeignKey(i => i.GameId)
        .HasPrincipalKey(i => i.Id);

      builder.Entity<Grandivydashboard.Models.App.SubRoom>()
        .HasOne(i => i.Room)
        .WithMany(i => i.SubRooms)
        .HasForeignKey(i => i.RoomId)
        .HasPrincipalKey(i => i.Id);

      // Configure the relationship from SubRoom to Bet.
      // A SubRoom has many Bets.
      builder.Entity<Grandivydashboard.Models.App.SubRoom>()
        .HasMany(s => s.Bets)
        .WithOne(b => b.SubRoom) // Each Bet has one SubRoom.
        .HasForeignKey(b => b.SubRoomId); // The foreign key is on the Bet entity.

      builder.Entity<Grandivydashboard.Models.App.Transaction>()
        .HasOne(i => i.Player)
        .WithMany(i => i.Transactions)
        .HasForeignKey(i => i.PlayerId)
        .HasPrincipalKey(i => i.Id);

      builder.Entity<Grandivydashboard.Models.App.Wallet>()
        .HasOne(i => i.Player)
        .WithOne(i => i.Wallet);

      builder.Entity<Grandivydashboard.Models.App.PlayerAnnouncement>()
        .HasOne(i => i.Announcement)
        .WithMany(i => i.PlayerAnnouncements)
        .HasForeignKey(i => i.AnnouncementId)
        .HasPrincipalKey(i => i.Id);

      builder.Entity<Grandivydashboard.Models.App.PlayerAnnouncement>()
        .HasOne(i => i.Player)
        .WithMany(i => i.PlayerAnnouncements)
        .HasForeignKey(i => i.PlayerId)
        .HasPrincipalKey(i => i.Id);

      builder.Entity<Grandivydashboard.Models.App.GameTable>()
        .Property(p => p.FirstLayoutName)
        .HasDefaultValueSql(@"''::character varying");

      this.OnModelBuilding(builder);
    }

    public DbSet<Grandivydashboard.Models.App.Announcement> Announcements { get; set; }
    public DbSet<Grandivydashboard.Models.App.Bet> Bets { get; set; }
    public DbSet<Grandivydashboard.Models.App.BetView> BetViews { get; set; }
    public DbSet<Grandivydashboard.Models.App.Game> Games { get; set; }
    public DbSet<Grandivydashboard.Models.App.GameTable> GameTables { get; set; }
    public DbSet<Grandivydashboard.Models.App.Notification> Notifications { get; set; }
    public DbSet<Grandivydashboard.Models.App.PlayerActivity> PlayerActivities { get; set; }
    public DbSet<Grandivydashboard.Models.App.PlayerAnnouncement> PlayerAnnouncements { get; set; }
    public DbSet<Grandivydashboard.Models.App.PlayerInvitationCode> PlayerInvitationCodes { get; set; }
    public DbSet<Grandivydashboard.Models.App.Player> Players { get; set; }
    public DbSet<Grandivydashboard.Models.App.Room> Rooms { get; set; }
    public DbSet<Grandivydashboard.Models.App.Setting> Settings { get; set; }
    public DbSet<Grandivydashboard.Models.App.SubRoom> SubRooms { get; set; }
    public DbSet<Grandivydashboard.Models.App.Transaction> Transactions { get; set; }
    public DbSet<Grandivydashboard.Models.App.Wallet> Wallets { get; set; }
    public DbSet<Grandivydashboard.Models.App.Round> Rounds { get; set; }
    public DbSet<Grandivydashboard.Models.App.RunningNumber> RunningNumbers { get; set; }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
      configurationBuilder.Conventions.Add(_ => new BlankTriggerAddingConvention());
    }

    // Optional: Automatically convert all DateTime to UTC on SaveChanges
    public override int SaveChanges()
    {
      HandleDateTimeKinds();
      return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
      HandleDateTimeKinds();
      return base.SaveChangesAsync(cancellationToken);
    }

    private void HandleDateTimeKinds()
    {
      var entries = ChangeTracker.Entries()
          .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

      foreach (var entry in entries)
      {
        foreach (var property in entry.Properties)
        {
          if (property.Metadata.ClrType == typeof(DateTime) ||
              property.Metadata.ClrType == typeof(DateTime?))
          {
            if (property.CurrentValue != null)
            {
              DateTime dateTime = (DateTime)property.CurrentValue;
              if (dateTime.Kind != DateTimeKind.Utc)
              {
                property.CurrentValue = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
              }
            }
          }
        }
      }
    }
  }
}
