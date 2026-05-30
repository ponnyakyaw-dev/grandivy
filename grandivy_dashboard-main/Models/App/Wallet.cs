using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("Wallets", Schema = "public")]
    public partial class Wallet
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        public Guid PlayerId { get; set; }

        [Required]
        public decimal Balance { get; set; }

        [Required]
        public string WalletAddress { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public Player Player { get; set; }
    }
}