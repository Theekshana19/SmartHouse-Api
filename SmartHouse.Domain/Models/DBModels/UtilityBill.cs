using SmartHouse.Domain.Primitive.BaseEntity;

namespace SmartHouse.Domain.Models.DBModels
{
    public class UtilityBill : BaseEntity
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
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

    }

    public enum UtilityType
    {
        Electricity = 0,
        Water = 1,
        Gas = 2,
        Internet = 3,
        Phone = 4,
        Other = 5
    }
}
