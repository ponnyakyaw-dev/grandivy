using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("Bets", Schema = "public")]
    public partial class Bet
    {
        [Key]
        public Guid Id { get; set; }

        public Guid PlayerId { get; set; }

        public Guid RoundId { get; set; }

        [Required]
        public string GameTableName { get; set; }

        [Required]
        public string BetRule { get; set; }

        public decimal Amount { get; set; }

        public decimal Odd { get; set; }

        public BetStatus BetStatus { get; set; }

        public decimal Payout { get; set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime CreatedAt { get; set; }

        public Guid SubRoomId { get; set; }

        [InverseProperty("Bet")]
        public virtual ICollection<BetView> BetViews { get; set; } = new List<BetView>();

        [ForeignKey("PlayerId")]
        [InverseProperty("Bets")]
        public virtual Player Player { get; set; }

        [ForeignKey("RoundId")]
        [InverseProperty("Bets")]
        public virtual Round Round { get; set; }

        [ForeignKey("SubRoomId")]
        [InverseProperty("Bets")]
        public virtual SubRoom SubRoom { get; set; }
    }
}