using SmartHouse.Domain.Models.DBModels;
using SmartHouse.Domain.Models.DTOs;

namespace SmartHouse.Application.Interfaces
{
    public interface IItemUsageService
    {
        Task<ItemUsageLog> LogUsageAsync(CreateItemUsageDto dto, Guid userId);
        Task<List<ItemUsageLog>> GetUsageLogsAsync(Guid itemId, Guid userId);
    }
}
