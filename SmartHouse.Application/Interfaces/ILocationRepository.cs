using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Application.Interfaces
{
    public interface ILocationRepository
    {
        Task<Location?> GetByIdAsync(Guid id);
        Task<IEnumerable<Location>> GetByUserIdAsync(Guid userId);
        Task<Location> CreateAsync(Location location);
        Task<Location> UpdateAsync(Location location);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsByNameForUserAsync(string name, Guid userId);
    }
}
