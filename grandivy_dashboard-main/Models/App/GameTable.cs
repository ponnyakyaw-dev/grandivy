using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("GameTables", Schema = "public")]
    public partial class GameTable
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        [ForeignKey("SubRoom")]
        public Guid SubRoomId { get; set; }

        public SubRoom SubRoom { get; set; }

        [Required]
        public string FirstLayoutName { get; set; } = default!;

        public decimal FirstOdds { get; set; } = 0;

        public string FirstRule { get; set; } = default!;

        [Required]
        public string SecondLayoutName { get; set; } = default!;

        public decimal SecondOdds { get; set; } = 0;

        public string SecondRule { get; set; } = default!;

        public decimal Sort { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class GameTableOrder
    {
        public Guid Id { get; set; }
        public int Order { get; set; }
    }
}