using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

public  class Announcement:BaseModel
{
   
    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public bool IsForAll { get; set; }

    [InverseProperty("Announcement")]
    public virtual ICollection<PlayerAnnouncement> PlayerAnnouncements { get; set; } = new List<PlayerAnnouncement>();
}
