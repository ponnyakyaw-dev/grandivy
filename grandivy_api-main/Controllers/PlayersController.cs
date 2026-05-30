using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using grandivyApi.Data;
using grandivyApi.Models;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Deltas;
using grandivyApi.Utils;
using Amazon.DynamoDBv2.DataModel;
using DeviceControl;

namespace grandivyApi.Controllers;

public class PlayersController : ODataController
{
   
    private readonly DataContext _db;
    private readonly IDynamoDBContext _dynamo;
    private readonly RandomNumberGenerator _rng;

    public PlayersController(DataContext dbContext, IDynamoDBContext dynamoDbContext)
    {
        _db = dbContext;
        _dynamo = dynamoDbContext;
        _rng = RandomNumberGenerator.Create();
    }

    // Existing methods remain the same...
    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public IQueryable<Player> Get()
    {
        try
        {
            return _db.Players;
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery(MaxExpansionDepth = 20, MaxAnyAllExpressionDepth = 5)]
    public SingleResult<Player> Get([FromODataUri] Guid key)
    {
        try
        {
            var result = _db.Players.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Post([FromBody] Player Player)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _db.Players.Add(Player);
            await _db.SaveChangesAsync();
            return Created(Player);
        }

        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    [EnableQuery]
    public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<Player> Player)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var exisitingPlayer = await _db.Players.FindAsync(key);

            if (exisitingPlayer == null)
            {
                return NotFound();
            }

            Player.Patch(exisitingPlayer);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlayerExists(key))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Updated(exisitingPlayer);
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
            var exisitingPlayer = await _db.Players.FindAsync(key);
            if (exisitingPlayer == null)
            {
                return NotFound();
            }

            _db.Players.Remove(exisitingPlayer);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            // Task.Run(() => _logger.LogErrorAsync($"Error: {ex.Message} - {ex.StackTrace}")).Wait();
            throw;
        }
    }

    private bool PlayerExists(Guid key)
    {
        return _db.Players.Any(g => g.Id == key);
    }

    // New authentication methods
    [HttpPost("v1/Register")]
    public async Task<IActionResult> Register([FromBody] PlayerRegistrationDto registrationDto)
    {
        try
        {
            // Check if username already exists
            if (await _db.Players.AnyAsync(p => p.Username == registrationDto.Username))
            {
                return Conflict("Username already exists");
            }

            // Check the invitationcode before register
            var invitation = _db.PlayerInvitationCodes.Where(c => c.InvitationCode == registrationDto.InvitationCode);

            if (!invitation.Any())
            {
                return StatusCode(400, "Invalid invitation code");
            }
            var isInvitationCodeUsed = await _db.Players.AnyAsync(p => p.InvitationId == invitation.First().Id);

            if (isInvitationCodeUsed)
            {
                return StatusCode(400, "Invitation code is already used.");

            }
            var hash = HashPassword(registrationDto.Password);
            var parts = hash.Split(':');

            byte[] saltBytes = Convert.FromBase64String(parts[0]);
            string salt = Convert.ToBase64String(saltBytes);


            // Create new player
            var player = new Player
            {
                Id = Guid.NewGuid(),
                Username = registrationDto.Username,
                Name = registrationDto.Name,
                InvitationId = invitation.First().Id,
                Password = hash,
                PasswordSalt = salt,
                FundPassword = registrationDto.FundPassword
            };

            var Wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                PlayerId = player.Id,
                Balance = 0,
                WalletAddress = CodeGenerator.GenerateAlphanumericCode(player.Id.ToString(), 10),
                CreatedAt = DateTime.UtcNow,
            };
            // Set password with salt and hash
            _db.Players.Add(player);
            _db.Wallets.Add(Wallet);
            await _db.SaveChangesAsync();

            return Created($"Player/{player.Id}", new { player.Id, player.Username });
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Registration failed");
        }
    }

    [HttpGet("v1/CheckActiveSession")]
    public async Task<IActionResult> CheckActiveSession(Guid playerId)
    {
        try
        {
            var player = await _db.Players
                .FirstOrDefaultAsync(p => p.Id == playerId);

            if (player == null)
            {
                return Unauthorized("User not found");
            }

            var existing = await _dynamo.LoadAsync<UserSession>("USER#" + player.Id);
            return Ok(existing);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Check active session failed");
        }
    }

    [HttpPost("v1/Login")]
    public async Task<IActionResult> Login([FromBody] PlayerLoginDto loginDto)
    {
        try
        {
            var player = await _db.Players
                .FirstOrDefaultAsync(p => p.Username == loginDto.Username);

            if (player == null)
            {
                return Unauthorized("User not found");
            }
            if (player.Status == PlayerStatus.Banned)
            {
                return Unauthorized("User account has banned.");
            }

            // Check if account is locked
            if (player.IsLocked && player.LockoutEnd > DateTime.UtcNow)
            {
                return Unauthorized($"Account is locked until {player.LockoutEnd}");
            }

            // Verify password
            if (!VerifyPassword(loginDto.Password, player.Password))
            {
                player.FailedLoginAttempts++;
                if (player.FailedLoginAttempts >= 5)
                {
                    player.IsLocked = true;
                    player.LockoutEnd = DateTime.UtcNow.AddMinutes(15);
                }

                await _db.SaveChangesAsync();
                return Unauthorized("Invalid username or password.");
            }

            // Reset login attempts
            player.FailedLoginAttempts = 0;
            player.IsLocked = false;
            player.LockoutEnd = null;
            player.LastLoginAt = DateTime.UtcNow;

            // Log activity
            _db.PlayerActivities.Add(new PlayerActivity
            {
                PlayerId = player.Id,
                LoginIp = loginDto.IPAddress,
                LastLoginTime = (DateTime)player.LastLoginAt,
                Location = loginDto.Location,
                BrowserType = loginDto.DeviceType
            });
            await _db.SaveChangesAsync();

            return Ok(new
            {
                player.Id,
                player.Username,
                player.LastLoginAt
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Login failed");
        }
    }

    [HttpPost("v1/Logout")]
    public async Task<IActionResult> Logout(Guid playerId)
    {
        try
        {
            var player = await _db.Players.FirstOrDefaultAsync(p => p.Id == playerId);

            if (player == null)
            {
                return Unauthorized("User not found");
            }
            player.LockoutEnd = DateTime.Now;

            var latestActivity = await _db.PlayerActivities.Where(a => a.PlayerId == player.Id)
                                        .OrderByDescending(a => a.LastLoginTime)
                                        .FirstOrDefaultAsync();


            latestActivity!.LastLogoutTime = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            // Delete session
            await _dynamo.DeleteAsync<UserSession>("USER#" + player.Id);

            return Ok("Logout successful");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Logout failed");
        }
    }

    [HttpPost("v1/Password")]
    public async Task<IActionResult> Update([FromBody] PlayerPassword player)
    {
        var existingplayer = await _db.Players.FirstOrDefaultAsync(p => p.Id == player.PlayerId);

        //check old password is correct or not
        if (!VerifyPassword(player.OldPassword, existingplayer!.Password))
        {
            return BadRequest("Incorrect Old password.");
        }

        //has new Password
        var hash = HashPassword(player.NewPassword);
        var parts = hash.Split(':');

        byte[] saltBytes = Convert.FromBase64String(parts[0]);
        string salt = Convert.ToBase64String(saltBytes);


        existingplayer.FailedLoginAttempts = 0;
        existingplayer.IsLocked = false;
        existingplayer.LockoutEnd = null;
        existingplayer.LastLoginAt = DateTime.UtcNow;
        existingplayer.Password = hash;

        _db.Players.Update(existingplayer);
        await _db.SaveChangesAsync();


        return Ok("Success");
    }

    // Password hashing method
    private string HashPassword(string password)
    {
        // Generate salt
        byte[] saltBytes = new byte[128 / 8];
        _rng.GetBytes(saltBytes);
        string salt = Convert.ToBase64String(saltBytes);

        // Hash password with salt
        using (var hmac = new HMACSHA256(saltBytes))
        {
            var passwordBytes = Encoding.UTF8.GetBytes(password);
            var hashBytes = hmac.ComputeHash(passwordBytes);
            string hash = Convert.ToBase64String(hashBytes);

            // Combine salt and hash
            return $"{salt}:{hash}";
        }
    }

    // Password verification method
    private bool VerifyPassword(string password, string storedHash)
    {
        // Split stored hash into salt and hash
        var parts = storedHash.Split(':');
        if (parts.Length != 2) return false;

        byte[] saltBytes = Convert.FromBase64String(parts[0]);
        string expectedHash = parts[1];

        // Compute hash with stored salt
        using (var hmac = new HMACSHA256(saltBytes))
        {
            var passwordBytes = Encoding.UTF8.GetBytes(password);
            var computedHash = Convert.ToBase64String(hmac.ComputeHash(passwordBytes));
            return computedHash == expectedHash;
        }
    }
}

// DTOs for login and registration
public class PlayerRegistrationDto
{
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string Name { get; set; }
    public required string InvitationCode { get; set; }
    public required string FundPassword { get; set; }
}

public class PlayerLoginDto
{
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string DeviceId { get; set; }
    public required string IPAddress { get; set; }
    public required string Location { get; set; }
    public required string DeviceType { get; set; }
}

public class PlayerLogout
{
    public required string Username { get; set; }
    public required string DeviceId { get; set; }
}


public class PlayerPassword
{
    public required Guid PlayerId { get; set; }
    public required string OldPassword { get; set; }
    public required string NewPassword { get; set; }

}