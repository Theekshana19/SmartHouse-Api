using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Application.Interfaces
{
    public interface IItemRepository
    {
        Task<Item?> GetByIdAsync(Guid id);
        IQueryable<Item> GetAllAsync();
        Task<Item> CreateAsync(Item item);
        Task<Item> UpdateAsync(Item item);
        Task<bool> DeleteAsync(Guid id);
        Task<List<Item>> GetItemsAsync(Guid userId);
    }
}
