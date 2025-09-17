using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Domain.Models.DTOs
{
    public class ItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public Guid LocationId { get; set; }
        public string? LocationName { get; set; }
        public string? SerialNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? Price { get; set; }
        public ItemStatus Status { get; set; }
        public string? Model { get; set; }
        public string? Manufacturer { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public float Quantity { get; set; }
        public int LowStockThreshold { get; set; }
    }

}
