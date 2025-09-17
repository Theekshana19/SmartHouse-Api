using Microsoft.AspNetCore.Mvc;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DTOs;

namespace SmartHouseApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RunOutLogController : ControllerBase
    {
        private readonly IRunOutLogService _service;

        public RunOutLogController(IRunOutLogService service)
        {
            _service = service;
        }

        [HttpPost("{userId}")]
        public async Task<ActionResult<ItemRunOutLogDto>> LogRunOut(Guid userId, [FromBody] CreateRunOutLogDto dto)
        {
            var result = await _service.LogRunOutAsync(dto, userId);
            return Ok(result);
        }

        [HttpGet("logs/{itemId}/{userId}")]
        public async Task<ActionResult<List<ItemRunOutLogDto>>> GetLogs(Guid itemId, Guid userId)
        {
            var logs = await _service.GetRunOutLogsAsync(itemId, userId);
            return Ok(logs);
        }
    }
}
