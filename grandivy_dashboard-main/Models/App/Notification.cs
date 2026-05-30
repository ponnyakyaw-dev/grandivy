using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("Notifications", Schema = "public")]
    public partial class Notification
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        public Guid PlayerId { get; set; }

        public Player Player { get; set; }

        [Required]
        public string Message { get; set; }

        public NotificationType NotificationType { get; set; } = NotificationType.Alert;

        public Guid? RelatedId { get; set; }

        public bool IsViewed { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }
    }
}