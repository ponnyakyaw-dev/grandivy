using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

[Index("InvitationId", Name = "IX_Players_InvitationId")]
[Index(nameof(Username), IsUnique = false)]
public  class Player:BaseModel
{
    public string Username { get; set; } = null!;

    public string Name { get; set; } = null!;

    public Guid InvitationId { get; set; }

    public string Password { get; set; } = null!;

    public string PasswordSalt { get; set; } = null!;

    public string FundPassword { get; set; } = null!;


    public DateTime? LastLoginAt { get; set; }

    public int FailedLoginAttempts { get; set; }

    public bool IsLocked { get; set; }

    public DateTime? LockoutEnd { get; set; }

    public PlayerStatus Status { get; set; }

    public bool Transfer { get; set; }

    [InverseProperty("Player")]
    public virtual ICollection<Bet> Bets { get; set; } = new List<Bet>();

    [ForeignKey("InvitationId")]
    [InverseProperty("Players")]
    public virtual PlayerInvitationCode Invitation { get; set; } = null!;

    [InverseProperty("Player")]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [InverseProperty("Player")]
    public virtual ICollection<PlayerActivity> PlayerActivities { get; set; } = new List<PlayerActivity>();

    [InverseProperty("Player")]
    public virtual ICollection<PlayerAnnouncement> PlayerAnnouncements { get; set; } = new List<PlayerAnnouncement>();

    [InverseProperty("Player")]
    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    [InverseProperty("Player")]
    public virtual Wallet? Wallet { get; set; }
}
