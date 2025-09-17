namespace SmartHouse.Domain.Models.DTOs
{
    public class CreateRunOutLogDto
    {
        public Guid ItemId { get; set; }
        public float QuantityBought { get; set; }
        public DateTime RunOutDate { get; set; } = DateTime.UtcNow;
    }
}
