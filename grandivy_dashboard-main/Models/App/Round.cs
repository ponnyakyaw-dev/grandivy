using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("Rounds", Schema = "public")]
    public partial class Round
    {
        [Key]
        public Guid Id { get; set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime StartTime { get; set; }

        public int RoundNumber { get; set; }

        public Guid RoomId { get; set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime EndTime { get; set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime DrawTime { get; set; }

        public string Result { get; set; }

        public int RoundStatus { get; set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime CreatedAt { get; set; }

        [InverseProperty("Round")]
        public virtual ICollection<Bet> Bets { get; set; } = new List<Bet>();

        [ForeignKey("RoomId")]
        [InverseProperty("Rounds")]
        public virtual Room Room { get; set; }

    }
}