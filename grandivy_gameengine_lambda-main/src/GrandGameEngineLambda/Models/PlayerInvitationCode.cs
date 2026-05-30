using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

public  class PlayerInvitationCode:BaseModel
{
    public Guid AgentId { get; set; }
    public string InvitationCode { get; set; } = null!;

    [InverseProperty("Invitation")]
    public virtual ICollection<Player> Players { get; set; } = new List<Player>();
}
