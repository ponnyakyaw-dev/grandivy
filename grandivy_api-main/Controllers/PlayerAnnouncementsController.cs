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

public class PlayerAnnouncementsController : ODataController
{
   
    private readonly DataContext _db;

    public PlayerAnnouncementsController(DataContext dbContext)
    {
        _db = dbContext;
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public IQueryable<PlayerAnnouncement> Get()
    {
        try
        {
            return _db.PlayerAnnouncements;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public SingleResult<PlayerAnnouncement> Get([FromODataUri] Guid key)
    {
        try
        {
            var result = _db.PlayerAnnouncements.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Post([FromBody] PlayerAnnouncement PlayerAnnouncement)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _db.PlayerAnnouncements.Add(PlayerAnnouncement);
            await _db.SaveChangesAsync();
            return Created(PlayerAnnouncement);
        }

        catch (Exception ex)
        {
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<PlayerAnnouncement> PlayerAnnouncement)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var exisitingPlayerAnnouncement = await _db.PlayerAnnouncements.FindAsync(key);

            if (exisitingPlayerAnnouncement == null)
            {
                return NotFound();
            }

            PlayerAnnouncement.Patch(exisitingPlayerAnnouncement);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlayerAnnouncementExists(key))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Updated(exisitingPlayerAnnouncement);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Delete([FromODataUri] Guid key)
    {
        try
        {
            var exisitingPlayerAnnouncement = await _db.PlayerAnnouncements.FindAsync(key);
            if (exisitingPlayerAnnouncement == null)
            {
                return NotFound();
            }

            _db.PlayerAnnouncements.Remove(exisitingPlayerAnnouncement);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    private bool PlayerAnnouncementExists(Guid key)
    {
        return _db.PlayerAnnouncements.Any(g => g.Id == key);
    }
}