using System.ComponentModel.DataAnnotations;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DBModels;
using SmartHouse.Domain.Models.DTOs;
using SmartHouse.Infrastructure.Interfaces;

namespace SmartHouse.Infrastructure.Services
{
    public class UtilityBillService : IUtilityBillService
    {
        private readonly IUtilityBillRepository _utilityBillRepository;
        private readonly IUserRepository _userRepository;

        public UtilityBillService(
            IUtilityBillRepository utilityBillRepository,
            IUserRepository userRepository)
        {
            _utilityBillRepository = utilityBillRepository;
            _userRepository = userRepository;
        }

        public async Task<UtilityBillDto> CreateBill(CreateUtilityBillDto billDto, Guid userId)
        {
            // Check if user exists
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new ValidationException("User not found");
            }

            var utilityBill = new UtilityBill
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Type = billDto.Type,
                Amount = billDto.Amount,
                Currency = billDto.Currency,
                BillDate = billDto.BillDate,
                DueDate = billDto.DueDate,
                IsPaid = billDto.IsPaid,
                PaidDate = billDto.PaidDate,
                Description = billDto.Description,
                ProviderName = billDto.ProviderName,
                MeterReading = billDto.MeterReading,
                ConsumptionUnits = billDto.ConsumptionUnits,
                CreatedAt = DateTime.UtcNow
            };

            var createdBill = await _utilityBillRepository.CreateAsync(utilityBill);

            // Return DTO
            return new UtilityBillDto
            {
                Id = createdBill.Id,
                Type = createdBill.Type,
                Amount = createdBill.Amount,
                Currency = createdBill.Currency,
                BillDate = createdBill.BillDate,
                DueDate = createdBill.DueDate,
                IsPaid = createdBill.IsPaid,
                PaidDate = createdBill.PaidDate,
                Description = createdBill.Description,
                ProviderName = createdBill.ProviderName,
                MeterReading = createdBill.MeterReading,
                ConsumptionUnits = createdBill.ConsumptionUnits,
                CreatedAt = createdBill.CreatedAt,
                UpdatedAt = createdBill.UpdatedAt
            };
        }

        public async Task<UtilityBillDto> GetBillById(Guid billId, Guid userId)
        {
            var bill = await _utilityBillRepository.GetByIdAsync(billId);
            if (bill == null || bill.UserId != userId)
            {
                throw new ValidationException("Bill not found or does not belong to the user");
            }

            return new UtilityBillDto
            {
                Id = bill.Id,
                Type = bill.Type,
                Amount = bill.Amount,
                Currency = bill.Currency,
                BillDate = bill.BillDate,
                DueDate = bill.DueDate,
                IsPaid = bill.IsPaid,
                PaidDate = bill.PaidDate,
                Description = bill.Description,
                ProviderName = bill.ProviderName,
                MeterReading = bill.MeterReading,
                ConsumptionUnits = bill.ConsumptionUnits,
                CreatedAt = bill.CreatedAt,
                UpdatedAt = bill.UpdatedAt
            };
        }

        public async Task<IEnumerable<UtilityBillDto>> GetBillsByUserId(Guid userId)
        {
            var bills = await _utilityBillRepository.GetByUserIdAsync(userId);
            var billDtos = new List<UtilityBillDto>();

            foreach (var bill in bills)
            {
                billDtos.Add(new UtilityBillDto
                {
                    Id = bill.Id,
                    Type = bill.Type,
                    Amount = bill.Amount,
                    Currency = bill.Currency,
                    BillDate = bill.BillDate,
                    DueDate = bill.DueDate,
                    IsPaid = bill.IsPaid,
                    PaidDate = bill.PaidDate,
                    Description = bill.Description,
                    ProviderName = bill.ProviderName,
                    MeterReading = bill.MeterReading,
                    ConsumptionUnits = bill.ConsumptionUnits,
                    CreatedAt = bill.CreatedAt,
                    UpdatedAt = bill.UpdatedAt
                });
            }

            return billDtos;
        }

        public async Task<UtilityBillDto> UpdateBill(Guid billId, UpdateUtilityBillDto billDto, Guid userId)
        {
            var utilityBill = await _utilityBillRepository.GetByIdAsync(billId);
            if (utilityBill == null || utilityBill.UserId != userId)
            {
                throw new ValidationException("Bill not found or does not belong to the user");
            }

            utilityBill.Type = billDto.Type;
            utilityBill.DueDate = billDto.DueDate;
            utilityBill.Amount = billDto.Amount;
            utilityBill.Currency = billDto.Currency ?? utilityBill.Currency;
            utilityBill.Description = billDto.Description ?? utilityBill.Description;
            utilityBill.ProviderName = billDto.ProviderName ?? utilityBill.ProviderName;
            utilityBill.MeterReading = billDto.MeterReading ?? utilityBill.MeterReading;
            utilityBill.ConsumptionUnits = billDto.ConsumptionUnits ?? utilityBill.ConsumptionUnits;
            utilityBill.IsPaid = billDto.IsPaid;
            utilityBill.PaidDate = billDto.PaidDate ?? utilityBill.PaidDate;
            utilityBill.UpdatedAt = DateTime.UtcNow;

            var updated = await _utilityBillRepository.UpdateAsync(utilityBill);
            if (!updated)
            {
                throw new ValidationException("Failed to update utility bill");
            }

            return new UtilityBillDto
            {
                Id = utilityBill.Id,
                Type = utilityBill.Type,
                Amount = utilityBill.Amount,
                Currency = utilityBill.Currency,
                BillDate = utilityBill.BillDate,
                DueDate = utilityBill.DueDate,
                IsPaid = utilityBill.IsPaid,
                PaidDate = utilityBill.PaidDate,
                Description = utilityBill.Description,
                ProviderName = utilityBill.ProviderName,
                MeterReading = utilityBill.MeterReading,
                ConsumptionUnits = utilityBill.ConsumptionUnits,
                CreatedAt = utilityBill.CreatedAt,
                UpdatedAt = utilityBill.UpdatedAt
            };
        }

        public async Task<UtilityBillDto> MarkAsPaid(Guid billId, Guid userId)
        {
            var bill = await _utilityBillRepository.GetByIdAsync(billId);
            if (bill == null || bill.UserId != userId)
            {
                throw new ValidationException("Bill not found or does not belong to the user");
            }

            if (bill.IsPaid)
            {
                throw new ValidationException("Bill is already marked as paid");
            }

            bill.IsPaid = true;
            bill.PaidDate = DateTime.UtcNow;
            bill.UpdatedAt = DateTime.UtcNow;

            await _utilityBillRepository.UpdateAsync(bill);

            // Return updated DTO
            return new UtilityBillDto
            {
                Id = bill.Id,
                Type = bill.Type,
                Amount = bill.Amount,
                Currency = bill.Currency,
                BillDate = bill.BillDate,
                DueDate = bill.DueDate,
                IsPaid = bill.IsPaid,
                PaidDate = bill.PaidDate,
                Description = bill.Description,
                ProviderName = bill.ProviderName,
                MeterReading = bill.MeterReading,
                ConsumptionUnits = bill.ConsumptionUnits,
                CreatedAt = bill.CreatedAt,
                UpdatedAt = bill.UpdatedAt
            };
        }

        public async Task<bool> DeleteBill(Guid billId, Guid userId)
        {
            var bill = await _utilityBillRepository.GetByIdAsync(billId);
            if (bill == null || bill.UserId != userId)
            {
                throw new ValidationException("Bill not found or does not belong to the user");
            }

            return await _utilityBillRepository.DeleteAsync(billId);
        }
    }
}