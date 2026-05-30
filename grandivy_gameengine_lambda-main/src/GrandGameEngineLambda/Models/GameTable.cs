using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

[Index("SubRoomId", Name = "IX_GameTables_SubRoomId")]
public  class GameTable:BaseModel
{
   

    public Guid SubRoomId { get; set; }

    public string FirstLayoutName { get; set; } = null!;

    public decimal FirstOdds { get; set; }

    public string? FirstRule { get; set; }

    public string SecondLayoutName { get; set; } = null!;

    public decimal SecondOdds { get; set; }

    public string? SecondRule { get; set; }

    public decimal Sort { get; set; }

    [ForeignKey("SubRoomId")]
    [InverseProperty("GameTables")]
    public virtual SubRoom? SubRoom { get; set; }
}
