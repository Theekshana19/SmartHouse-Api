using SmartHouse.Domain.Models.DTOs;

namespace SmartHouse.Application.Interfaces
{
    public interface IItemService
    {
        Task<IEnumerable<ItemDto>> GetItemsAsync(Guid userId);
        Task<ItemDto> GetItemByIdAsync(Guid id);
        Task<ItemDto> CreateItemAsync(CreateItemDto createItemDto, Guid userId);
        Task<ItemDto> UpdateItemAsync(Guid id, UpdateItemDto updateItemDto, Guid userId);
        Task DeleteItemAsync(Guid id, Guid userId);
    }
}
