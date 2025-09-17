using System.ComponentModel.DataAnnotations;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DBModels;
using SmartHouse.Domain.Models.DTOs;
using SmartHouse.Infrastructure.Interfaces;

namespace SmartHouse.Infrastructure.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepository;
        private readonly IUserRepository _userRepository;

        public LocationService(
            ILocationRepository locationRepository,
            IUserRepository userRepository)
        {
            _locationRepository = locationRepository;
            _userRepository = userRepository;
        }

        public async Task<LocationDto> CreateLocationAsync(CreateLocationDto locationDto, Guid userId)
        {
            // Check if user exists
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new ValidationException("User not found");
            }

            // Check if location with same name already exists for this user
            bool exists = await _locationRepository.ExistsByNameForUserAsync(locationDto.Name, userId);
            if (exists)
            {
                throw new ValidationException("A location with this name already exists");
            }

            // Create new location
            var location = new Location
            {
                Id = Guid.NewGuid(),
                Name = locationDto.Name,
                Description = locationDto.Description,
                Type = locationDto.Type,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            // Save to repository
            var createdLocation = await _locationRepository.CreateAsync(location);

            // Return DTO
            return new LocationDto
            {
                Id = createdLocation.Id,
                Name = createdLocation.Name,
                Description = createdLocation.Description,
                Type = createdLocation.Type,
            };
        }

        public async Task<LocationDto?> GetLocationByIdAsync(Guid id, Guid userId)
        {
            var location = await _locationRepository.GetByIdAsync(id);

            if (location == null || location.UserId != userId)
            {
                return null;
            }

            return new LocationDto
            {
                Id = location.Id,
                Name = location.Name,
                Description = location.Description,
                Type = location.Type,
            };
        }

        public async Task<IEnumerable<LocationDto>> GetLocationsByUserIdAsync(Guid userId)
        {
            var locations = await _locationRepository.GetByUserIdAsync(userId);

            return locations.Select(location => new LocationDto
            {
                Id = location.Id,
                Name = location.Name,
                Description = location.Description,
                Type = location.Type,
            });
        }

        public async Task<LocationDto> UpdateLocationAsync(Guid id, UpdateLocationDto locationDto, Guid userId)
        {
            var location = await _locationRepository.GetByIdAsync(id);

            if (location == null)
            {
                throw new ValidationException("Location not found");
            }

            if (location.UserId != userId)
            {
                throw new ValidationException("You don't have permission to update this location");
            }

            // Check if new name conflicts with existing locations
            if (location.Name != locationDto.Name)
            {
                bool exists = await _locationRepository.ExistsByNameForUserAsync(locationDto.Name, userId);
                if (exists)
                {
                    throw new ValidationException("A location with this name already exists");
                }
            }

            // Update location
            location.Name = locationDto.Name;
            location.Description = locationDto.Description;
            location.Type = locationDto.Type;
            location.UpdatedAt = DateTime.UtcNow;

            // Save changes
            var updatedLocation = await _locationRepository.UpdateAsync(location);

            // Return DTO
            return new LocationDto
            {
                Id = updatedLocation.Id,
                Name = updatedLocation.Name,
                Description = updatedLocation.Description,
                Type = updatedLocation.Type,

            };
        }

        public async Task<bool> DeleteLocationAsync(Guid id, Guid userId)
        {
            var location = await _locationRepository.GetByIdAsync(id);

            if (location == null)
            {
                return false;
            }

            if (location.UserId != userId)
            {
                return false;
            }

            return await _locationRepository.DeleteAsync(id);
        }

        public async Task<bool> LocationExistsByNameAsync(string name, Guid userId)
        {
            return await _locationRepository.ExistsByNameForUserAsync(name, userId);
        }
    }
}
