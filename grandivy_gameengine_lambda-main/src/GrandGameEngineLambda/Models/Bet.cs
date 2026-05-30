using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

[Index("PlayerId", Name = "IX_Bets_PlayerId")]
[Index("RoundId", Name = "IX_Bets_RoundId")]
public class Bet : BaseModel
{
    public Guid PlayerId { get; set; }

    public Guid RoundId { get; set; }

    public Guid SubRoomId { get; set; }

    public string GameTableName { get; set; } = null!;

    public string BetRule { get; set; } = null!;

    public decimal Amount { get; set; }

    public decimal Odd { get; set; }

    public BetStatus BetStatus { get; set; } = BetStatus.Pending;

    public decimal Payout { get; set; }


    [InverseProperty("Bet")]
    public virtual ICollection<BetView> BetViews { get; set; } = new List<BetView>();

    [ForeignKey("PlayerId")]
    [InverseProperty("Bets")]
    public virtual Player? Player { get; set; }

    [ForeignKey("RoundId")]
    [InverseProperty("Bets")]
    public virtual Round? Round { get; set; }

    [ForeignKey("SubRoomId")]
    [InverseProperty("Bets")]
    public virtual SubRoom? SubRoom { get; set; }

}
