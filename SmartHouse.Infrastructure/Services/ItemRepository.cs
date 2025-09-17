using Microsoft.EntityFrameworkCore;
using SmartHouse.Application.Data;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Infrastructure.Services
{
    public class ItemRepository : IItemRepository
    {
        private readonly ApplicationDbContext _context;

        public ItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Item?> GetByIdAsync(Guid id)
        {
            return await _context.Items
                .Include(i => i.Category)
                .Include(i => i.Location)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public IQueryable<Item> GetAllAsync()
        {
            return _context.Items.AsQueryable();
        }

        public async Task<Item> CreateAsync(Item item)
        {
            await _context.Items.AddAsync(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<Item> UpdateAsync(Item item)
        {
            _context.Items.Update(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return false;
            }

            _context.Items.Remove(item);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<List<Item>> GetItemsAsync(Guid userId)
        {
            return await _context.Items
                .Include(i => i.Category)
                .Include(i => i.Location)
                .Where(i => i.UserId == userId)
                .ToListAsync();
        }
    }
}
