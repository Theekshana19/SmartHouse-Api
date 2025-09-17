using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Application.Interfaces
{
    public interface IRunOutLogRepository
    {
        Task<ItemRunOutLog> CreateAsync(ItemRunOutLog log);
        Task<List<ItemRunOutLog>> GetLogsByItemAsync(Guid itemId, Guid userId);
    }
}
