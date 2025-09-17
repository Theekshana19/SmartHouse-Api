using SmartHouse.Domain.Primitive.BaseEntity;

namespace SmartHouse.Domain.Models.DBModels
{
    public class RefreshToken : BaseEntity
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public bool IsRevoked { get; set; }

        // Navigation property
        public User User { get; set; } = null!;
    }
}
