using Microsoft.AspNetCore.Mvc;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DTOs;

namespace SmartHouseApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemUsageController : ControllerBase
    {
        private readonly IItemUsageService _itemUsageService;

        public ItemUsageController(IItemUsageService itemUsageService)
        {
            _itemUsageService = itemUsageService;
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> LogUsage([FromBody] CreateItemUsageDto dto, Guid userId)
        {
            if (dto.UsedQuantity <= 0)
                return BadRequest("Used quantity must be greater than 0.");

            var result = await _itemUsageService.LogUsageAsync(dto, userId);
            return Ok(result);
        }

        [HttpGet("logs/{itemId}/{userId}")]
        public async Task<IActionResult> GetLogs(Guid itemId, Guid userId)
        {
            var logs = await _itemUsageService.GetUsageLogsAsync(itemId, userId);
            return Ok(logs);
        }
    }

}
