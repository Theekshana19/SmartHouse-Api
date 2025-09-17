using Microsoft.EntityFrameworkCore;
using SmartHouse.Application.Data;
using SmartHouse.Application.Interfaces;
using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Infrastructure.Repositories
{
    public class UtilityBillRepository : IUtilityBillRepository
    {
        private readonly ApplicationDbContext _context;

        public UtilityBillRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UtilityBill> CreateAsync(UtilityBill utilityBill)
        {
            await _context.UtilityBills.AddAsync(utilityBill);
            await _context.SaveChangesAsync();
            return utilityBill;
        }

        public async Task<UtilityBill> GetByIdAsync(Guid id) => await _context.UtilityBills
                .FirstOrDefaultAsync(b => b.Id == id);

        public async Task<IEnumerable<UtilityBill>> GetByUserIdAsync(Guid userId)
        {
            return await _context.UtilityBills
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> UpdateAsync(UtilityBill utilityBill)
        {
            _context.UtilityBills.Update(utilityBill);
            int result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var bill = await _context.UtilityBills.FindAsync(id);
            if (bill == null)
                return false;

            _context.UtilityBills.Remove(bill);
            int result = await _context.SaveChangesAsync();
            return result > 0;
        }
    }
}