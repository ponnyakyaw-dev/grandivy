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

public class RoomsController : ODataController
{
   
    private readonly DataContext _db;

    public RoomsController(DataContext dbContext)
    {
        // _logger = logger;
        // _logger.InitializeAsync().Wait(); // Initialize CloudWatch logger
        _db = dbContext;
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public IQueryable<Room> Get()
    {
        try
        {
            return _db.Rooms;
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public SingleResult<Room> Get([FromODataUri] Guid key)
    {
        try
        {
            var result = _db.Rooms.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Post([FromBody] Room Room)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _db.Rooms.Add(Room);
            await _db.SaveChangesAsync();
            return Created(Room);
        }

        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<Room> Room)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var exisitingRoom = await _db.Rooms.FindAsync(key);

            if (exisitingRoom == null)
            {
                return NotFound();
            }

            Room.Patch(exisitingRoom);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RoomExists(key))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Updated(exisitingRoom);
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
            var exisitingRoom = await _db.Rooms.FindAsync(key);
            if (exisitingRoom == null)
            {
                return NotFound();
            }

            _db.Rooms.Remove(exisitingRoom);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    private bool RoomExists(Guid key)
    {
        return _db.Rooms.Any(g => g.Id == key);
    }
}