namespace SmartHouse.Domain.Models.DBModels
{
    public class ItemRunOutLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ItemId { get; set; }
        public float QuantityBought { get; set; }
        public DateTime RunOutDate { get; set; }
        public DateTime PredictedRunOutDate { get; set; } // to be filled later by AI
        public Guid UserId { get; set; }
        public Item Item { get; set; } = null!;
    }
}
