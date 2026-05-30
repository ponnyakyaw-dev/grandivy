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

public class TransactionsController : ODataController
{
   
    private readonly DataContext _db;

    public TransactionsController(DataContext dbContext)
    {
        // _logger = logger;
        // _logger.InitializeAsync().Wait(); // Initialize CloudWatch logger
        _db = dbContext;
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public IQueryable<Transaction> Get()
    {
        try
        {
            return _db.Transactions;
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public SingleResult<Transaction> Get([FromODataUri] Guid key)
    {
        try
        {
            var result = _db.Transactions.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Post([FromBody] Transaction Transaction)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _db.Transactions.Add(Transaction);

            if (TransactionType.Withdrawal == Transaction.TransactionType)
            {
                var player = await _db.Players.Where(x => x.Id == Transaction.PlayerId).FirstOrDefaultAsync();

                var checkwallet = await _db.Wallets.Where(x => x.PlayerId == Transaction.PlayerId).FirstOrDefaultAsync();


                if (player == null || player.Wallet == null)
                {
                    return BadRequest("Player or Wallet not found.");
                }
                if (Transaction.Amount > player.Wallet.Balance)
                {
                    return BadRequest("Insufficient balance.");
                }

                player!.Wallet!.Balance -= Transaction.Amount;

                _db.Players.Update(player);
            }

            await _db.SaveChangesAsync();
            return Created(Transaction);
        }

        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<Transaction> Transaction)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var exisitingTransaction = await _db.Transactions.FindAsync(key);

            if (exisitingTransaction == null)
            {
                return NotFound();
            }

            Transaction.Patch(exisitingTransaction);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TransactionExists(key))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Updated(exisitingTransaction);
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
            var exisitingTransaction = await _db.Transactions.FindAsync(key);
            if (exisitingTransaction == null)
            {
                return NotFound();
            }

            _db.Transactions.Remove(exisitingTransaction);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    private bool TransactionExists(Guid key)
    {
        return _db.Transactions.Any(g => g.Id == key);
    }
}