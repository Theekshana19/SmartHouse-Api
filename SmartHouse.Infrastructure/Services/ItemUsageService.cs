using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DBModels;
using SmartHouse.Domain.Models.DTOs;

namespace SmartHouse.Infrastructure.Services
{
    public class ItemUsageService : IItemUsageService
    {
        private readonly IItemUsageRepository _usageRepo;

        public ItemUsageService(IItemUsageRepository usageRepo)
        {
            _usageRepo = usageRepo;
        }

        public async Task<ItemUsageLog> LogUsageAsync(CreateItemUsageDto dto, Guid userId)
        {
            var usage = new ItemUsageLog
            {
                ItemId = dto.ItemId,
                UsedQuantity = dto.UsedQuantity,
                UsedOn = dto.UsedOn,
                UserId = userId
            };

            return await _usageRepo.CreateAsync(usage);
        }

        public async Task<List<ItemUsageLog>> GetUsageLogsAsync(Guid itemId, Guid userId)
        {
            return await _usageRepo.GetUsageLogsByItemAsync(itemId, userId);
        }
    }

}
