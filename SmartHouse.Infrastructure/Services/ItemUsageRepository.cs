using Microsoft.EntityFrameworkCore;
using SmartHouse.Application.Data;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Infrastructure.Services
{
    public class ItemUsageRepository : IItemUsageRepository
    {
        private readonly ApplicationDbContext _context;

        public ItemUsageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ItemUsageLog> CreateAsync(ItemUsageLog log)
        {
            await _context.ItemUsageLogs.AddAsync(log);
            await _context.SaveChangesAsync();
            return log;
        }

        public async Task<List<ItemUsageLog>> GetUsageLogsByItemAsync(Guid itemId, Guid userId)
        {
            return await _context.ItemUsageLogs
                .Where(u => u.ItemId == itemId && u.UserId == userId)
                .OrderByDescending(u => u.UsedOn)
                .ToListAsync();
        }
    }

}
