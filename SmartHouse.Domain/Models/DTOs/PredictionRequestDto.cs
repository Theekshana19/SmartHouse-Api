using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SmartHouse.Domain.Models.DTOs
{
    public class PredictionRequestDto
    {
        [JsonPropertyName("Quantity")]
        public float Quantity { get; set; }

        [JsonPropertyName("ItemName")]
        public string ItemName { get; set; }

        [JsonPropertyName("Category")]
        public string Category { get; set; }

        [JsonPropertyName("Location")]
        public string Location { get; set; }

    }
}
