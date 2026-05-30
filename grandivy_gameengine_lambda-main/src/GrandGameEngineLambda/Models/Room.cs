using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

[Index("GameId", Name = "IX_Rooms_GameId")]
public class Room : BaseModel
{
    public Guid GameId { get; set; }

    public decimal BalanceRequirement { get; set; }

    public decimal MinBet { get; set; }

    public string Name { get; set; } = null!;

    public int Sort { get; set; }

    public string? Image { get; set; }

    [ForeignKey("GameId")]
    [InverseProperty("Rooms")]
    public virtual Game? Game { get; set; }
    public float MaximumBettingAmount {get;set;}

    [InverseProperty("Room")]
    public virtual ICollection<SubRoom> SubRooms { get; set; } = new List<SubRoom>();
    
    [InverseProperty("Room")]
    public virtual ICollection<Round> Rounds{ get; set; } = new List<Round>();
}
