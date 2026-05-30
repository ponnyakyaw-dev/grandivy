using Microsoft.EntityFrameworkCore;
using GrandGameEngineLambda.Models;

namespace GrandGameEngineLambda.Data
{
    public partial class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Announcement> Announcements { get; set; }
        public virtual DbSet<Bet> Bets { get; set; }
        public virtual DbSet<BetView> BetViews { get; set; }
        public virtual DbSet<Game> Games { get; set; }
        public virtual DbSet<GameTable> GameTables { get; set; }
        public virtual DbSet<Notification> Notifications { get; set; }
        public virtual DbSet<Player> Players { get; set; }
        public virtual DbSet<PlayerActivity> PlayerActivities { get; set; }
        public virtual DbSet<PlayerAnnouncement> PlayerAnnouncements { get; set; }
        public virtual DbSet<PlayerInvitationCode> PlayerInvitationCodes { get; set; }
        public virtual DbSet<Room> Rooms { get; set; }
        public virtual DbSet<Round> Rounds { get; set; }
        public virtual DbSet<RunningNumber> RunningNumbers { get; set; }
        public virtual DbSet<Setting> Settings { get; set; }
        public virtual DbSet<SubRoom> SubRooms { get; set; }
        public virtual DbSet<Transaction> Transactions { get; set; }
        public virtual DbSet<Wallet> Wallets { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Fallback configuration or throw exception
                throw new InvalidOperationException("The DbContext is not configured with a connection string.");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Announcement>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            modelBuilder.Entity<Bet>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.HasOne(d => d.Round).WithMany(p => p.Bets)
                    .HasPrincipalKey(p => p.Id)
                    .HasForeignKey(d => d.RoundId);

                entity.HasOne(d => d.SubRoom).WithMany(p => p.Bets)
                    .HasPrincipalKey(p => p.Id)
                    .HasForeignKey(d => d.SubRoomId);
            });

            modelBuilder.Entity<BetView>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            modelBuilder.Entity<Game>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            modelBuilder.Entity<GameTable>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.FirstLayoutName).HasDefaultValueSql("''::character varying");
            });

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            modelBuilder.Entity<Player>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            modelBuilder.Entity<PlayerActivity>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            modelBuilder.Entity<PlayerAnnouncement>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            modelBuilder.Entity<PlayerInvitationCode>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            modelBuilder.Entity<Round>(entity =>
            {
                entity.Property(e => e.RoundNumber).HasDefaultValue(0);
            });

            modelBuilder.Entity<Setting>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            modelBuilder.Entity<SubRoom>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.HasMany(e => e.Bets)
                    .WithOne(b => b.SubRoom)
                    .HasForeignKey(b => b.SubRoomId);
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<Wallet>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}