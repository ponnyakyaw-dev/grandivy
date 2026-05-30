using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.OData.Results;
using grandivyApi.Data;
using grandivyApi.Models;
using Microsoft.Extensions.Caching.Memory;

namespace grandivyApi.Controllers;

public class RoundsController : ODataController
{
    private readonly DataContext _db;

    private readonly IMemoryCache _cache;

    public RoundsController(DataContext dbContext, IMemoryCache cache)
    {
        
        _db = dbContext;
        _cache = cache;
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public IQueryable<Round> Get()
    {
        try
        {
            string cacheKey = "todayRounds";

            if (!_cache.TryGetValue(cacheKey, out List<Round>? cachedRounds))
            {
                // Cache miss: Fetch data and store it in cache
                cachedRounds = _db.Rounds.ToList();
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(60 * 24)); // Cache expires in 24 hours

                _cache.Set(cacheKey, cachedRounds, cacheOptions);
            }

            if (cachedRounds == null)
            {
                return Enumerable.Empty<Round>().AsQueryable();
            }

            return cachedRounds.AsQueryable();

            // return _db.Rounds;
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public SingleResult<Round> Get([FromODataUri] Guid key)
    {
        try
        {
            var result = _db.Rounds.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Post([FromBody] Round Round)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _db.Rounds.Add(Round);
            await _db.SaveChangesAsync();
            return Created(Round);
        }

        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<Round> Round)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var exisitingRound = await _db.Rounds.FindAsync(key);

            if (exisitingRound == null)
            {
                return NotFound();
            }

            Round.Patch(exisitingRound);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RoundExists(key))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Updated(exisitingRound);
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
            var exisitingRound = await _db.Rounds.FindAsync(key);
            if (exisitingRound == null)
            {
                return NotFound();
            }

            _db.Rounds.Remove(exisitingRound);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    private bool RoundExists(Guid key)
    {
        return _db.Rounds.Any(g => g.Id == key);
    }
}