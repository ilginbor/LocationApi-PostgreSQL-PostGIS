using LocationApi.Data;
using LocationApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.IO;

namespace LocationApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LocationsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Location>>> GetLocations()
        {
            return await _context.Locations
                .OrderBy(x => x.Id)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Location>> GetLocation(int id)
        {
            var location = await _context.Locations.FindAsync(id);

            if (location == null)
            {
                return NotFound();
            }

            return location;
        }

        [HttpPost]
        public async Task<ActionResult<Location>> CreateLocation(Location location)
        {
            location.CreatedAt = DateTime.UtcNow;

            var point = new NetTopologySuite.Geometries.Point(location.Longitude, location.Latitude)
            {
                SRID = 4326
            };

            var writer = new WKTWriter();
            location.Wkt = writer.Write(point);
            location.Geom = point;

            _context.Locations.Add(location);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLocation), new { id = location.Id }, location);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLocation(int id, Location updatedLocation)
        {
            var location = await _context.Locations.FindAsync(id);

            if (location == null)
            {
                return NotFound();
            }

            location.Name = updatedLocation.Name;
            location.Latitude = updatedLocation.Latitude;
            location.Longitude = updatedLocation.Longitude;

            var point = new NetTopologySuite.Geometries.Point(location.Longitude, location.Latitude)
            {
                SRID = 4326
            };

            var writer = new WKTWriter();
            location.Wkt = writer.Write(point);
            location.Geom = point;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLocation(int id)
        {
            var location = await _context.Locations.FindAsync(id);

            if (location == null)
            {
                return NotFound();
            }

            _context.Locations.Remove(location);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}