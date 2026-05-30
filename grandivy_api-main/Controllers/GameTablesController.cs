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

public class GameTablesController : ODataController
{
   
    private readonly DataContext _db;

    public GameTablesController(DataContext dbContext)
    {
        // _logger = logger;
        // _logger.InitializeAsync().Wait(); // Initialize CloudWatch logger
        _db = dbContext;
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public IQueryable<GameTable> Get()
    {
        try
        {
            return _db.GameTables.OrderBy(gt => gt.Sort);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public SingleResult<GameTable> Get([FromODataUri] Guid key)
    {
        try
        {
            var result = _db.GameTables.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Post([FromBody] GameTable GameTable)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _db.GameTables.Add(GameTable);
            await _db.SaveChangesAsync();
            return Created(GameTable);
        }

        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<GameTable> GameTable)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var exisitingGameTable = await _db.GameTables.FindAsync(key);

            if (exisitingGameTable == null)
            {
                return NotFound();
            }

            GameTable.Patch(exisitingGameTable);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GameTableExists(key))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Updated(exisitingGameTable);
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
            var exisitingGameTable = await _db.GameTables.FindAsync(key);
            if (exisitingGameTable == null)
            {
                return NotFound();
            }

            _db.GameTables.Remove(exisitingGameTable);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    private bool GameTableExists(Guid key)
    {
        return _db.GameTables.Any(g => g.Id == key);
    }
}