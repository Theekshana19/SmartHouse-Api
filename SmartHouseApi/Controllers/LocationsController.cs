using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DTOs;

namespace SmartHouseApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationsController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetLocations(Guid userId)
        {
            var locations = await _locationService.GetLocationsByUserIdAsync(userId);
            return Ok(locations);
        }

        [HttpGet("{id}/{userId}")]
        public async Task<IActionResult> GetLocation(Guid id, Guid userId)
        {
            var location = await _locationService.GetLocationByIdAsync(id, userId);

            if (location == null)
            {
                return NotFound();
            }

            return Ok(location);
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> CreateLocation([FromBody] CreateLocationDto locationDto, Guid userId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {

                var createdLocation = await _locationService.CreateLocationAsync(locationDto, userId);
                return Ok(createdLocation);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while creating the location." });
            }
        }

        [HttpPut("{id}/{userId}")]
        public async Task<IActionResult> UpdateLocation(Guid id, [FromBody] UpdateLocationDto locationDto, Guid userId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var updatedLocation = await _locationService.UpdateLocationAsync(id, locationDto, userId);
                return Ok(updatedLocation);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while updating the location." });
            }
        }

        [HttpDelete("{id}/{userId}")]
        public async Task<IActionResult> DeleteLocation(Guid id, Guid userId)
        {
            var result = await _locationService.DeleteLocationAsync(id, userId);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("name-exists/{name}")]
        public async Task<IActionResult> CheckNameExists(string name)
        {
            var userId = GetUserId();
            var exists = await _locationService.LocationExistsByNameAsync(name, userId);
            return Ok(exists);
        }

        private Guid GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("User ID not found or invalid");
            }
            return userId;
        }
    }
}
