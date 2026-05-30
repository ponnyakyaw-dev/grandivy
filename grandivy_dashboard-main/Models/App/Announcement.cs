using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("Announcements", Schema = "public")]
    public partial class Announcement
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Message { get; set; }

        public bool IsForAll { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public virtual ICollection<PlayerAnnouncement> PlayerAnnouncements { get; set; }
    }
}