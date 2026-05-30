using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("SubRooms", Schema = "public")]
    public partial class SubRoom
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public Guid RoomId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int Sort { get; set; }

        public string GameRules { get; set; }

        public string GameModel { get; set; }

        public DateTime CreatedAt { get; set; }

        public Room Room { get; set; }

        public ICollection<GameTable> GameTables { get; set; }

        public virtual ICollection<Bet> Bets { get; set; }
    }

    public class SubRoomOrder
    {
        public Guid Id { get; set; }
        public int Order { get; set; }
    }
}