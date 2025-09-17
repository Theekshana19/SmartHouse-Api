using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Infrastructure.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
