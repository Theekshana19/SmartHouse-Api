using SmartHouse.Domain.Models.DTOs;

namespace SmartHouse.Application.Interfaces
{
    public interface IRunOutLogService
    {
        Task<ItemRunOutLogDto> LogRunOutAsync(CreateRunOutLogDto dto, Guid userId);
        Task<List<ItemRunOutLogDto>> GetRunOutLogsAsync(Guid itemId, Guid userId);
    }
}
