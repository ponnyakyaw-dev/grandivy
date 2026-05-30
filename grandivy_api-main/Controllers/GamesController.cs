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

public class GamesController : ODataController
{
   
    private readonly DataContext _db;

    public GamesController(DataContext dbContext)
    {
        // _logger = logger;
        // _logger.InitializeAsync().Wait(); // Initialize CloudWatch logger
        _db = dbContext;
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public IQueryable<Game> Get()
    {
        try
        {
            return _db.Games;
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public SingleResult<Game> Get([FromODataUri] Guid key)
    {
        try
        {
            var result = _db.Games.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Post([FromBody] Game Game)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _db.Games.Add(Game);
            await _db.SaveChangesAsync();
            return Created(Game);
        }

        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<Game> Game)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var exisitingGame = await _db.Games.FindAsync(key);

            if (exisitingGame == null)
            {
                return NotFound();
            }

            Game.Patch(exisitingGame);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GameExists(key))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Updated(exisitingGame);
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
            var exisitingGame = await _db.Games.FindAsync(key);
            if (exisitingGame == null)
            {
                return NotFound();
            }

            _db.Games.Remove(exisitingGame);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    private bool GameExists(Guid key)
    {
        return _db.Games.Any(g => g.Id == key);
    }
}