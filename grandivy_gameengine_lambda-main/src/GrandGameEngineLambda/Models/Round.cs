using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

[Index("Id", Name = "AK_Rounds_Id", IsUnique = true)]
[Index("RoomId", Name = "IX_Rounds_RoomId")]
public class Round : BaseModel
{
    public DateTime StartTime { get; set; }

    public int RoundNumber { get; set; }

    public Guid RoomId { get; set; }

    public DateTime EndTime { get; set; }

    public DateTime DrawTime { get; set; }

    public string? Result { get; set; }

    public RoundStatus RoundStatus { get; set; }

    [InverseProperty("Round")]
    public virtual ICollection<Bet> Bets { get; set; } = new List<Bet>();
    
    [ForeignKey("RoomId")]
    [InverseProperty("Rounds")]
    public virtual Room Room { get; set; } = null!;
}
