using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("PlayerAnnouncements", Schema = "public")]
    public partial class PlayerAnnouncement
    {
        [Required]
        public Guid PlayerId { get; set; }

        [Required]
        public Guid AnnouncementId { get; set; }

        [Required]
        public Guid Id { get; set; }

        public DateTime? ReadAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public Announcement Announcement { get; set; }

        public Player Player { get; set; }

    }
}