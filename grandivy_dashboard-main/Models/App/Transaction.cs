using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("Transactions", Schema = "public")]
    public partial class Transaction
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        [Required]
        public Guid PlayerId { get; set; }

        public Guid? RelateId { get; set; }

        public Player Player { get; set; }

        [Required]
        public TransactionType TransactionType { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;

        public DateTime TransactionTime { get; set; } = DateTime.UtcNow;

        public string? Evident { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        [Required]
        public string PaymentAddress { get; set; }
        public Guid? AgentId { get; set; }

        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}