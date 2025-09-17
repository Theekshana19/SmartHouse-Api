using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DTOs;

namespace SmartHouseApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UtilityBillsController : ControllerBase
    {
        private readonly IUtilityBillService _utilityBillService;

        public UtilityBillsController(IUtilityBillService utilityBillService)
        {
            _utilityBillService = utilityBillService;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetBills(Guid userId)
        {
            var bills = await _utilityBillService.GetBillsByUserId(userId);
            return Ok(bills);
        }

        [HttpGet("{id}/{userId}")]
        public async Task<IActionResult> GetBill(Guid id, Guid userId)
        {
            var bill = await _utilityBillService.GetBillById(id, userId);
            if (bill == null)
            {
                return NotFound();
            }
            return Ok(bill);
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> CreateBill([FromBody] CreateUtilityBillDto billDto, Guid userId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdBill = await _utilityBillService.CreateBill(billDto, userId);
                return Ok(createdBill);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while creating the utility bill." });
            }
        }

        [HttpPut("{id}/{userId}")]
        public async Task<IActionResult> UpdateBill(Guid id, [FromBody] UpdateUtilityBillDto billDto, Guid userId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updatedBill = await _utilityBillService.UpdateBill(id, billDto, userId);
                return Ok(updatedBill);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while updating the utility bill." });
            }
        }

        [HttpPatch("{id}/{userId}/pay")]
        public async Task<IActionResult> MarkBillAsPaid(Guid id, Guid userId)
        {
            try
            {
                var updatedBill = await _utilityBillService.MarkAsPaid(id, userId);
                return Ok(updatedBill);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while marking the bill as paid." });
            }
        }

        [HttpDelete("{id}/{userId}")]
        public async Task<IActionResult> DeleteBill(Guid id, Guid userId)
        {
            var result = await _utilityBillService.DeleteBill(id, userId);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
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