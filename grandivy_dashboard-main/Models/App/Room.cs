using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("Rooms", Schema = "public")]
    public partial class Room
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        public Guid GameId { get; set; }

        [Required]
        public decimal BalanceRequirement { get; set; }

        [Required]
        public decimal MinBet { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int Sort { get; set; }

        [Required]
        public float MaximumBettingAmount { get; set; }


        public string Image { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Game Game { get; set; }

        public ICollection<SubRoom> SubRooms { get; set; }
        public ICollection<Round> Rounds { get; set; }

    }
}