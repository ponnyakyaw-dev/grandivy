using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("Games", Schema = "public")]
    public partial class Game
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public GameType GameType { get; set; } = GameType.Big;

        [Required]
        public GameStatus Status { get; set; } = GameStatus.Active;
        public DateTime CreatedAt { get; set; }
        public string Image { get; set; }

        public ICollection<Room> Rooms { get; set; }
    }
}