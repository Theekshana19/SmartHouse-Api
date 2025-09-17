using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Domain.Models.DTOs
{
    public class UtilityBillDto
    {
        public Guid Id { get; set; }
        public UtilityType Type { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public DateTime BillDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }
        public string? Description { get; set; }
        public string? ProviderName { get; set; }
        public decimal? MeterReading { get; set; }
        public string? ConsumptionUnits { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
