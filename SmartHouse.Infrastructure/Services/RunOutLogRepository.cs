using Microsoft.EntityFrameworkCore;
using SmartHouse.Application.Data;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Infrastructure.Services
{
    public class RunOutLogRepository : IRunOutLogRepository
    {
        private readonly ApplicationDbContext _context;

        public RunOutLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ItemRunOutLog> CreateAsync(ItemRunOutLog log)
        {
            await _context.ItemRunOutLogs.AddAsync(log);
            await _context.SaveChangesAsync();
            return log;
        }

        public async Task<List<ItemRunOutLog>> GetLogsByItemAsync(Guid itemId, Guid userId)
        {
            return await _context.ItemRunOutLogs
                .Where(l => l.ItemId == itemId && l.UserId == userId)
                .OrderByDescending(l => l.RunOutDate)
                .ToListAsync();
        }
    }
}