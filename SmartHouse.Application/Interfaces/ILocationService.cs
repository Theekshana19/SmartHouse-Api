using SmartHouse.Domain.Models.DTOs;

namespace SmartHouse.Application.Interfaces
{
    public interface ILocationService
    {
        Task<LocationDto> CreateLocationAsync(CreateLocationDto locationDto, Guid userId);
        Task<LocationDto?> GetLocationByIdAsync(Guid id, Guid userId);
        Task<IEnumerable<LocationDto>> GetLocationsByUserIdAsync(Guid userId);
        Task<LocationDto> UpdateLocationAsync(Guid id, UpdateLocationDto locationDto, Guid userId);
        Task<bool> DeleteLocationAsync(Guid id, Guid userId);
        Task<bool> LocationExistsByNameAsync(string name, Guid userId);
    }
}
