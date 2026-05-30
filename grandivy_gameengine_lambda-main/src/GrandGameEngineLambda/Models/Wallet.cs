using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

[Index("PlayerId", Name = "IX_Wallets_PlayerId", IsUnique = true)]
public  class Wallet:BaseModel
{
   

    public Guid PlayerId { get; set; }

    public decimal Balance { get; set; }

    public string WalletAddress { get; set; } = null!;


    [ForeignKey("PlayerId")]
    [InverseProperty("Wallet")]
    public virtual Player? Player { get; set; }
}
