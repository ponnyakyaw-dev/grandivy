using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

[Index("PlayerId", Name = "IX_Notifications_PlayerId")]
public  class Notification:BaseModel
{
    public Guid PlayerId { get; set; }

    public string Message { get; set; } = null!;

    public NotificationType NotificationType { get; set; }

    public Guid? RelatedId { get; set; }

    public bool IsViewed { get; set; }


    [ForeignKey("PlayerId")]
    [InverseProperty("Notifications")]
    public virtual Player? Player { get; set; }
}
