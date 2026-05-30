using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

[Index("PlayerId", Name = "IX_PlayerActivities_PlayerId")]
public  class PlayerActivity:BaseModel
{
    public Guid PlayerId { get; set; }

    [Column("LoginIP")]
    public string? LoginIp { get; set; }

    public DateTime? LastLoginTime { get; set; }

    public DateTime? LastLogoutTime { get; set; }

    public string? BrowserType { get; set; }

    public string? Location { get; set; }

    [ForeignKey("PlayerId")]
    [InverseProperty("PlayerActivities")]
    public virtual Player Player { get; set; } = null!;
}
