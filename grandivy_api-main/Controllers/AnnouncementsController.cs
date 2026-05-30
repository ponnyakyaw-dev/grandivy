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

public class AnnouncementsController : ODataController
{
   
    private readonly DataContext _db;

    public AnnouncementsController(DataContext dbContext)
    {
        _db = dbContext;
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public IQueryable<Announcement> Get()
    {
        try
        {
            return _db.Announcements;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public SingleResult<Announcement> Get([FromODataUri] Guid key)
    {
        try
        {
            var result = _db.Announcements.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Post([FromBody] Announcement Announcement)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _db.Announcements.Add(Announcement);
            await _db.SaveChangesAsync();
            return Created(Announcement);
        }

        catch (Exception ex)
        {
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<Announcement> Announcement)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var exisitingAnnouncement = await _db.Announcements.FindAsync(key);

            if (exisitingAnnouncement == null)
            {
                return NotFound();
            }

            Announcement.Patch(exisitingAnnouncement);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AnnouncementExists(key))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Updated(exisitingAnnouncement);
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
            var exisitingAnnouncement = await _db.Announcements.FindAsync(key);
            if (exisitingAnnouncement == null)
            {
                return NotFound();
            }

            _db.Announcements.Remove(exisitingAnnouncement);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    private bool AnnouncementExists(Guid key)
    {
        return _db.Announcements.Any(g => g.Id == key);
    }
}