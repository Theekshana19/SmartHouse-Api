using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Domain.Models.DTOs
{
    public class LocationDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public LocationType Type { get; set; }
    }
}
