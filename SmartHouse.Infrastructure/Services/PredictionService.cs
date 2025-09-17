using SmartHouse.Application.Interfaces;

namespace SmartHouse.Infrastructure.Services
{
    public class PredictionService
    {
        private readonly IItemRepository _itemRepository;

        public PredictionService(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        //public async Task<int> PredictReorderPoint(Guid itemId, Guid userId)
        //{
        //    var item = await _itemRepository.GetByIdAsync(itemId);
        //    if (item.UserId != userId) throw new UnauthorizedAccessException();
        //    // Simple rule: Reorder point = LowStockThreshold + buffer (e.g., 20% of threshold)
        //    return item.LowStockThreshold + (int)(item.LowStockThreshold * 0.2);
        //}
    }
}
