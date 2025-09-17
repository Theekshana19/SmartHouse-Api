using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartHouse.Domain.Primitive.BaseEntity;

namespace SmartHouse.Domain.Models.DBModels
{
    public class Item : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid CategoryId { get; set; }
        public Guid LocationId { get; set; }
        public string? SerialNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? Price { get; set; }
        public ItemStatus Status { get; set; }
        public string? Model { get; set; }
        public string? Manufacturer { get; set; }
        public string? ImageUrl { get; set; }
        public Guid UserId { get; set; }
        public float Quantity { get; set; }
        public int LowStockThreshold { get; set; }

        // Navigation properties
        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }
        [ForeignKey("LocationId")]
        public virtual Location? Location { get; set; }

    }

    public enum ItemStatus
    {
        Available = 0,
        InUse = 1,
        Maintenance = 2,
        OutOfStock = 3
    }
}
