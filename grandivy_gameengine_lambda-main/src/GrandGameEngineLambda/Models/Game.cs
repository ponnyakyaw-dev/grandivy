using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

public  class Game:BaseModel
{
    public string Name { get; set; } = null!;

    public int GameType { get; set; }

    public int Status { get; set; }

    public string? Image { get; set; }

    [InverseProperty("Game")]
    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}
