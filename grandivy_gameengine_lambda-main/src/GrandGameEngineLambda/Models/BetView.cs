using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

[Index("BetId", Name = "IX_BetViews_BetId")]
public  class BetView:BaseModel
{
    public Guid BetId { get; set; }

    [ForeignKey("BetId")]
    [InverseProperty("BetViews")]
    public virtual Bet? Bet { get; set; }
}
