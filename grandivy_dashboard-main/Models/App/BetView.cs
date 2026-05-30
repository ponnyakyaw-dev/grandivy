using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("BetViews", Schema = "public")]
    public partial class BetView
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        [ForeignKey("Bet")]
        public Guid BetId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Bet Bet { get; set; } = default!;
    }
}