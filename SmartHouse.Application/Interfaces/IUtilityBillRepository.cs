using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Application.Interfaces
{
    public interface IUtilityBillRepository
    {
        Task<UtilityBill> GetByIdAsync(Guid id);
        Task<IEnumerable<UtilityBill>> GetByUserIdAsync(Guid userId);
        Task<UtilityBill> CreateAsync(UtilityBill utilityBill);
        Task<bool> UpdateAsync(UtilityBill utilityBill);
        Task<bool> DeleteAsync(Guid id);
    }
}
