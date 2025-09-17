namespace SmartHouse.Domain.Models.DBModels
{
    public class ItemUsageLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ItemId { get; set; }
        public double UsedQuantity { get; set; }
        public DateTime UsedOn { get; set; }
        public Guid UserId { get; set; }
        public Item Item { get; set; }
    }
}
