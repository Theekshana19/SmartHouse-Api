using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Infrastructure.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(Guid id);
        Task<User> CreateAsync(User user);
        Task<bool> EmailExistsAsync(string email);
        Task<User> UpdateAsync(User user);
    }
}
