using System.Security.Cryptography;
using grandivyApi;
using grandivyApi.Data;
using grandivyApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;

public class TransferController : ControllerBase
{
   
    private readonly DataContext _db;

    public TransferController(DataContext dbContext)
    {
        _db = dbContext;
    }

    [HttpPost("v1/Transfer")]
    public async Task<IActionResult> Amount([FromBody] TransferModel request)
    {
        var player1 = await _db.Players.FirstOrDefaultAsync(x => x.Id == request.TransferFrom);
        var player2 = await _db.Players.FirstOrDefaultAsync(x => x.Id == request.TransferTo);

        if (player1 == null || player2 == null)
        {
            return StatusCode(400, "Player not found.");
        }
        if (player1.Transfer == false)
        {
            return StatusCode(400, "This user hasn't permission to transfer amount");
        }

        var transferFromWallet = await _db.Wallets.FirstOrDefaultAsync(f => f.PlayerId == player1.Id);
        var transferToWallet = await _db.Wallets.FirstOrDefaultAsync(f => f.PlayerId == player2.Id);

        if (transferFromWallet == null || transferToWallet == null)
        {
            return StatusCode(400, "Wallet not found.");
        }

        if (transferFromWallet.Balance < request.Amount)
        {
            return StatusCode(400, "Insufficient balance in the sender's wallet.");
        }

        // Subtract from sender
        transferFromWallet.Balance -= request.Amount;
        var tran1 = new Transaction
        {
            PlayerId = player1.Id,
            TransactionType = TransactionType.TransferAmount,
            Amount = -request.Amount,
            PaymentMethod = "Internal Transfer",
            Status = TransactionStatus.Success,
            PaymentAddress = $"transfer to  {player2.Name}",
            TransactionTime = DateTime.UtcNow
        };
        _db.Transactions.Add(tran1);
        _db.Wallets.Update(transferFromWallet);

        // Add to receiver
        transferToWallet.Balance += request.Amount;
        var tran2 = new Transaction
        {
            PlayerId = player2.Id,
            TransactionType = TransactionType.TransferAmount,
            Amount = request.Amount,
            PaymentMethod = "Internal Transfer",
            Status = TransactionStatus.Success,
            PaymentAddress = $"receive from  {player1.Name}",
            TransactionTime = DateTime.UtcNow
        };
        _db.Transactions.Add(tran2);
        _db.Wallets.Update(transferToWallet);

        await _db.SaveChangesAsync();

        return Ok("Transfer completed successfully.");
    }


    public class TransferModel
    {
        public Guid TransferFrom { get; set; }
        public Guid TransferTo { get; set; }
        public decimal Amount { get; set; }

    }
}