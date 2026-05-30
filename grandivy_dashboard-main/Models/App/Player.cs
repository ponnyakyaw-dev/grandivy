using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("Players", Schema = "public")]
    public partial class Player
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public Guid InvitationId { get; set; }

        public PlayerInvitationCode PlayerInvitationCode { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string PasswordSalt { get; set; }

        [Required]
        public string FundPassword { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public DateTime? LastLoginAt { get; set; }

        [Required]
        public int FailedLoginAttempts { get; set; }

        public bool IsLocked { get; set; }

        public DateTime? LockoutEnd { get; set; }

        [Required]
        public PlayerStatus Status { get; set; } = PlayerStatus.Pending;
        public bool Transfer { get; set; } = false;

        public virtual Wallet Wallet { get; set; }
        public ICollection<Bet> Bets { get; set; }

        public ICollection<Transaction> Transactions { get; set; }

        public ICollection<PlayerActivity> PlayerActivities { get; set; }

        public ICollection<Notification> Notifications { get; set; }

        public virtual ICollection<PlayerAnnouncement> PlayerAnnouncements { get; set; }
    }
}