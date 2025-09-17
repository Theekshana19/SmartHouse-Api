using SmartHouse.Domain.Models.DTOs;

namespace SmartHouse.Application.Interfaces
{
    public interface IUtilityBillService
    {
        Task<UtilityBillDto> CreateBill(CreateUtilityBillDto billDto, Guid userId);
        Task<UtilityBillDto> GetBillById(Guid billId, Guid userId);
        Task<IEnumerable<UtilityBillDto>> GetBillsByUserId(Guid userId);
        Task<UtilityBillDto> UpdateBill(Guid billId, UpdateUtilityBillDto billDto, Guid userId);
        Task<UtilityBillDto> MarkAsPaid(Guid billId, Guid userId);
        Task<bool> DeleteBill(Guid billId, Guid userId);
    }
}
