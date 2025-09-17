using Microsoft.EntityFrameworkCore;
using SmartHouse.Application.Data;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Infrastructure.Services
{
    public class LocationRepository : ILocationRepository
    {
        private readonly ApplicationDbContext _context;

        public LocationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Location?> GetByIdAsync(Guid id)
        {
            return await _context.Locations
                .Include(l => l.User)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<Location>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Locations
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }

        public async Task<Location> CreateAsync(Location location)
        {
            await _context.Locations.AddAsync(location);
            await _context.SaveChangesAsync();
            return location;
        }

        public async Task<Location> UpdateAsync(Location location)
        {
            _context.Locations.Update(location);
            await _context.SaveChangesAsync();
            return location;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var location = await _context.Locations.FindAsync(id);
            if (location == null)
            {
                return false;
            }

            _context.Locations.Remove(location);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> ExistsByNameForUserAsync(string name, Guid userId)
        {
            return await _context.Locations
                .AnyAsync(l => l.Name.ToLower() == name.ToLower() && l.UserId == userId);
        }
    }
}
