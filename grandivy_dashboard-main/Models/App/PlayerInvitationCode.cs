using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("PlayerInvitationCodes", Schema = "public")]
    public partial class PlayerInvitationCode
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        public Guid AgentId { get; set; }

        [Required]
        public string InvitationCode { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public ICollection<Player> Players { get; set; }
    }
}