using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

[Index("RoomId", Name = "IX_SubRooms_RoomId")]
public class SubRoom : BaseModel
{
    public Guid RoomId { get; set; }

    public string Name { get; set; } = null!;

    public int Sort { get; set; }

    public string? GameRules { get; set; }

    public string? GameModel { get; set; }

    public GameRoomType GameRoomType { get; set; } = GameRoomType.all;

    [InverseProperty("SubRoom")]
    public virtual ICollection<GameTable> GameTables { get; set; } = new List<GameTable>();

    [InverseProperty("SubRoom")]
    public virtual ICollection<Bet> Bets { get; set; } = new List<Bet>();

    [ForeignKey("RoomId")]
    [InverseProperty("SubRooms")]
    public virtual Room? Room { get; set; }
}
