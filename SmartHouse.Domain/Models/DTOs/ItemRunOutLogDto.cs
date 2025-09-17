namespace SmartHouse.Domain.Models.DTOs
{
    public class ItemRunOutLogDto
    {
        public Guid Id { get; set; }
        public Guid ItemId { get; set; }
        public float QuantityBought { get; set; }
        public DateTime RunOutDate { get; set; }
        public DateTime? PredictedRunOutDate { get; set; }
        public Guid UserId { get; set; }
    }
}
