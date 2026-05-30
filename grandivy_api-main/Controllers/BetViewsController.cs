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

public class BetViewsController : ODataController
{
   
    private readonly DataContext _db;

    public BetViewsController(DataContext dbContext)
    {
        // _logger = logger;
        // _logger.InitializeAsync().Wait(); // Initialize CloudWatch logger
        _db = dbContext;
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public IQueryable<BetView> Get()
    {
        try
        {
            return _db.BetViews;
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public SingleResult<BetView> Get([FromODataUri] Guid key)
    {
        try
        {
            var result = _db.BetViews.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Post([FromBody] BetView BetView)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                // return BadRequest(ModelState);
                throw new Exception("Invalid model state");
            }
            _db.BetViews.Add(BetView);
            BetView.CreatedAt = BetView.CreatedAt.ToUniversalTime();
            await _db.SaveChangesAsync();
            return Created(BetView);
        }

        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<BetView> BetView)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var exisitingBetView = await _db.BetViews.FindAsync(key);

            if (exisitingBetView == null)
            {
                return NotFound();
            }

            BetView.Patch(exisitingBetView);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BetViewExists(key))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Updated(exisitingBetView);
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
            var exisitingBetView = await _db.BetViews.FindAsync(key);
            if (exisitingBetView == null)
            {
                return NotFound();
            }

            _db.BetViews.Remove(exisitingBetView);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    private bool BetViewExists(Guid key)
    {
        return _db.BetViews.Any(g => g.Id == key);
    }
}