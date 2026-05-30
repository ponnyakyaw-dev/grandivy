using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

[Index("AnnouncementId", Name = "IX_PlayerAnnouncements_AnnouncementId")]
[Index("PlayerId", Name = "IX_PlayerAnnouncements_PlayerId")]
public  class PlayerAnnouncement:BaseModel
{
    public Guid PlayerId { get; set; }

    public Guid AnnouncementId { get; set; }

    public DateTime? ReadAt { get; set; }

    [ForeignKey("AnnouncementId")]
    [InverseProperty("PlayerAnnouncements")]
    public virtual Announcement Announcement { get; set; } = null!;

    [ForeignKey("PlayerId")]
    [InverseProperty("PlayerAnnouncements")]
    public virtual Player Player { get; set; } = null!;
}
