using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Application.Interfaces
{
    public interface IItemUsageRepository
    {
        Task<ItemUsageLog> CreateAsync(ItemUsageLog log);
        Task<List<ItemUsageLog>> GetUsageLogsByItemAsync(Guid itemId, Guid userId);
    }
}
