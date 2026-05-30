using Microsoft.AspNetCore.Mvc;
using System.Net;
using MaxMind.GeoIP2; // For MaxMind.GeoIP2 SDK
using MaxMind.GeoIP2.Exceptions; // For handling lookup errors
using System.Reflection; // For getting assembly location

namespace grandivyApi.Controllers;

[ApiController]
[Route("v1/playerips")]
public class PlayerIpsController : ControllerBase
{
    private readonly string _databasePath;

    public PlayerIpsController()
    {
        // Determine the path to your .mmdb file
        var assemblyLocation = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        _databasePath = Path.Combine(assemblyLocation, "Databases", "GeoLite2-City.mmdb");

        // Ensure the database file exists
        if (!System.IO.File.Exists(_databasePath))
        {
            // This is a critical error during development/startup, throw an exception or log it prominently
            throw new FileNotFoundException($"GeoLite2-City.mmdb not found at: {_databasePath}. Please ensure it's copied to the output directory.");
        }
    }

    [HttpGet("GetMyIp")]
    public IActionResult GetMyIp()
    {
        try
        {
            var clientIp = GetClientIpAddress();
            if (IsValidIpAddress(clientIp))
            {
                return Ok(new { IpAddress = clientIp });
            }
            else
            {
                return BadRequest("Invalid IP address format");
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Failed to retrieve IP address");
        }
    }

    [HttpGet("GetMyIpAndLocation")]
    public IActionResult GetMyIpAndLocation()
    {
        try
        {
            var clientIp = GetClientIpAddress();
            if (IsValidIpAddress(clientIp) && !IsPrivateIpAddress(clientIp))
            {
                using (var reader = new DatabaseReader(_databasePath))
                {
                    try
                    {
                        var cityResponse = reader.City(clientIp);

                        return Ok(new
                        {
                            IpAddress = clientIp,
                            City = cityResponse.City?.Name,
                            Region = cityResponse.Subdivisions.FirstOrDefault()?.Name,
                            Country = cityResponse.Country?.Name,
                            // Add more details as needed
                        });
                    }
                    catch (AddressNotFoundException)
                    {
                        return Ok(new { IpAddress = clientIp, Message = "Location not found for this IP in the database." });
                    }
                    catch (GeoIP2Exception ex)
                    {
                        // Handle other GeoIP2 specific errors
                        return StatusCode(500, $"Geolocation error: {ex.Message}");
                    }
                }
            }
            else if (IsPrivateIpAddress(clientIp))
            {
                return Ok(new { IpAddress = clientIp, Message = "Private IP address, cannot determine public location." });
            }
            else
            {
                return BadRequest("Invalid IP address format");
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            return StatusCode(500, "Failed to retrieve IP address or location: " + ex.Message);
        }
    }

    // ... (Keep your existing GetClientIpAddress, IsValidIpAddress, IsPrivateIpAddress methods) ...
    private string GetClientIpAddress()
    {
        // Priority 1: X-Forwarded-For (ALB standard)
        var xForwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(xForwardedFor))
        {
            // Take the first IP from comma-separated list
            var clientIp = xForwardedFor.Split(',')[0].Trim();
            if (!string.IsNullOrEmpty(clientIp) && clientIp != "unknown")
            {
                return clientIp;
            }
        }

        // Priority 2: X-Real-IP
        var xRealIp = Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(xRealIp) && xRealIp != "unknown")
        {
            return xRealIp;
        }

        // Priority 3: Remote IP Address (will be ALB IP)
        var remoteIp = Request.HttpContext.Connection.RemoteIpAddress;
        if (remoteIp != null)
        {
            // Handle IPv6 mapped to IPv4
            if (remoteIp.IsIPv4MappedToIPv6)
            {
                return remoteIp.MapToIPv4().ToString();
            }
            return remoteIp.ToString();
        }

        return "0.0.0.0";
    }

    private bool IsValidIpAddress(string ipAddress)
    {
        return System.Net.IPAddress.TryParse(ipAddress, out _);
    }

    private bool IsPrivateIpAddress(string ipAddress)
    {
        if (!System.Net.IPAddress.TryParse(ipAddress, out var ip))
            return false;

        // Check for private IP ranges
        var bytes = ip.GetAddressBytes();

        // IPv4 private ranges
        if (bytes.Length == 4)
        {
            // 10.0.0.0/8
            if (bytes[0] == 10)
                return true;

            // 172.16.0.0/12
            if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31)
                return true;

            // 192.168.0.0/16
            if (bytes[0] == 192 && bytes[1] == 168)
                return true;

            // 127.0.0.0/8 (loopback)
            if (bytes[0] == 127)
                return true;
        }

        return false;
    }
}