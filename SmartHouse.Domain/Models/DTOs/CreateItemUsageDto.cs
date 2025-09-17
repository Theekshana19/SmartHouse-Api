namespace SmartHouse.Domain.Models.DTOs
{
    public class CreateItemUsageDto
    {
        public Guid ItemId { get; set; }
        public double UsedQuantity { get; set; }
        public DateTime UsedOn { get; set; }
    }
}
