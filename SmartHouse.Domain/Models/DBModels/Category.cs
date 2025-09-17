using System.ComponentModel.DataAnnotations.Schema;
using SmartHouse.Domain.Primitive.BaseEntity;

namespace SmartHouse.Domain.Models.DBModels
{
    public class Category : BaseEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public Guid UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
        public virtual ICollection<Item> Items { get; set; } = new List<Item>();
    }

}

