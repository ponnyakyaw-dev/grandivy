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

public class PlayerInvitationCodesController : ODataController
{
   
    private readonly DataContext _db;

    public PlayerInvitationCodesController(DataContext dbContext)
    {
    
        _db = dbContext;
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public IQueryable<PlayerInvitationCode> Get()
    {
        try
        {
            return _db.PlayerInvitationCodes;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public SingleResult<PlayerInvitationCode> Get([FromODataUri] Guid key)
    {
        try
        {
            var result = _db.PlayerInvitationCodes.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Post([FromBody] PlayerInvitationCode PlayerInvitationCode)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _db.PlayerInvitationCodes.Add(PlayerInvitationCode);
            await _db.SaveChangesAsync();
            return Created(PlayerInvitationCode);
        }

        catch (Exception ex)
        {
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<PlayerInvitationCode> PlayerInvitationCode)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var exisitingPlayerInvitationCode = await _db.PlayerInvitationCodes.FindAsync(key);

            if (exisitingPlayerInvitationCode == null)
            {
                return NotFound();
            }

            PlayerInvitationCode.Patch(exisitingPlayerInvitationCode);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlayerInvitationCodeExists(key))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Updated(exisitingPlayerInvitationCode);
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
            var exisitingPlayerInvitationCode = await _db.PlayerInvitationCodes.FindAsync(key);
            if (exisitingPlayerInvitationCode == null)
            {
                return NotFound();
            }

            _db.PlayerInvitationCodes.Remove(exisitingPlayerInvitationCode);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    private bool PlayerInvitationCodeExists(Guid key)
    {
        return _db.PlayerInvitationCodes.Any(g => g.Id == key);
    }
}