using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("PlayerActivities", Schema = "public")]
    public partial class PlayerActivity
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        public Guid PlayerId { get; set; }

        [Column("LoginIP")]
        public string LoginIP { get; set; }

        public DateTime? LastLoginTime { get; set; }

        public DateTime? LastLogoutTime { get; set; }

        public string BrowserType { get; set; }

        public string Location { get; set; }

        public virtual Player Player { get; set; }
    }
}