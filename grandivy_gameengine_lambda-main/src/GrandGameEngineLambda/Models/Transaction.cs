using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

[Index("PlayerId", Name = "IX_Transactions_PlayerId")]
public  class Transaction:BaseModel
{  
    public Guid PlayerId { get; set; }

    public Guid? RelateId { get; set; }

    public TransactionType TransactionType { get; set; }

    public decimal Amount { get; set; }

    public TransactionStatus Status { get; set; }

    public DateTime TransactionTime { get; set; }

    public string? Evident { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public string PaymentAddress { get; set; } = null!;

    public Guid? AgentId { get; set; }

    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("PlayerId")]
    [InverseProperty("Transactions")]
    public virtual Player? Player { get; set; }
}
