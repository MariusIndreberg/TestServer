using Microsoft.AspNetCore.Mvc;
using MySweetServer.Models;

namespace MySweetServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitiesController : ControllerBase
{
    // In-memory seed data (could later be replaced with DB or injected repository)
    private static readonly List<City> Cities = new()
    {
        new City(1, "New York"),
        new City(2, "London"),
        new City(3, "Tokyo"),
        new City(4, "Sydney"),
        new City(5, "Paris"),
        new City(6, "Berlin"),
        new City(7, "Toronto"),
        new City(8, "San Francisco"),
        new City(9, "Rome"),
        new City(10, "Madrid")
    };

    /// <summary>
    /// Get all cities. Supports optional case-insensitive filtering via ?q= substring.
    /// </summary>
    [HttpGet]
    public ActionResult<IEnumerable<City>> GetAll([FromQuery] string? q)
    {
        var results = string.IsNullOrWhiteSpace(q)
            ? Cities
            : Cities.Where(c => c.Name.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(results);
    }

    /// <summary>
    /// Get a single city by id.
    /// </summary>
    [HttpGet("{id:int}")]
    public ActionResult<City> GetById(int id)
    {
        var city = Cities.FirstOrDefault(c => c.Id == id);
        return city is null ? NotFound() : Ok(city);
    }

    /// <summary>
    /// Returns just the plain list of names (string[]) for lightweight clients.
    /// </summary>
    [HttpGet("names")] // /api/cities/names
    public ActionResult<IEnumerable<string>> GetNames()
        => Ok(Cities.Select(c => c.Name));
}
