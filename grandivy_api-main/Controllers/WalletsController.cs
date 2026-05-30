using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.OData.Results;
using grandivyApi.Data;
using grandivyApi.Models;

namespace grandivyApi.Controllers;

public class WalletsController : ODataController
{
   
    private readonly DataContext _db;

    public WalletsController(DataContext dbContext)
    {
        // _logger = logger;
        // _logger.InitializeAsync().Wait(); // Initialize CloudWatch logger
        _db = dbContext;
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public IQueryable<Wallet> Get()
    {
        try
        {
            return _db.Wallets;
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public SingleResult<Wallet> Get([FromODataUri] Guid key)
    {
        try
        {
            var result = _db.Wallets.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Post([FromBody] Wallet Wallet)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _db.Wallets.Add(Wallet);
            await _db.SaveChangesAsync();
            return Created(Wallet);
        }

        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<Wallet> Wallet)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var exisitingWallet = await _db.Wallets.FindAsync(key);

            if (exisitingWallet == null)
            {
                return NotFound();
            }

            Wallet.Patch(exisitingWallet);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WalletExists(key))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Updated(exisitingWallet);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Delete([FromODataUri] Guid key)
    {
        try
        {
            var exisitingWallet = await _db.Wallets.FindAsync(key);
            if (exisitingWallet == null)
            {
                return NotFound();
            }

            _db.Wallets.Remove(exisitingWallet);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    private bool WalletExists(Guid key)
    {
        return _db.Wallets.Any(g => g.Id == key);
    }

    [HttpPost("v1/SendPaymentEvidence")]
    public async Task<IActionResult> SendPaymentEvidence([FromBody] CashInDto cashInDto)
    {
        try
        {
            // Create new player
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = cashInDto.Amount,
                PaymentMethod = cashInDto.PaymentMethod,
                PaymentAddress = cashInDto.PaymentAddress,
                PlayerId = cashInDto.PlayerId,
                TransactionTime = DateTime.UtcNow,

            };

            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync();

            return Created(transaction);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Send Payment Evidence failed");
        }
    }
}

public class CashInDto
{
    public required string WalletAddress { get; set; }
    public required decimal Amount { get; set; }
    public required string PaymentMethod { get; set; }
    public Guid PlayerId { get; set; }
    public required string PaymentAddress { get; set; }
}