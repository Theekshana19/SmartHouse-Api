namespace SmartHouse.Domain.Models.DBModels
{
    public class RunOutPredictionRequest
    {
        public float Quantity { get; set; }
        public string ItemName { get; set; } = "";
        public string Category { get; set; } = "";
        public string Location { get; set; } = "";
    }
}
