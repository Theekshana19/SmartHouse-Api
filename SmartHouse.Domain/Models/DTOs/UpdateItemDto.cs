using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Domain.Models.DTOs
{
    public class UpdateItemDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public Guid CategoryId { get; set; }
        public Guid LocationId { get; set; }
        public string? SerialNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? Price { get; set; }
        public ItemStatus? Status { get; set; }
        public string? Model { get; set; }
        public string? Manufacturer { get; set; }
        public string? ImageUrl { get; set; }
        public float Quantity { get; set; } // Current stock
        public int LowStockThreshold { get; set; }
    }
}
