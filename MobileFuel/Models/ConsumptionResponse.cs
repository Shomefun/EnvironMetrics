namespace MobileFuel_extraction.Models
{
    public class ConsumptionResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public ConsumptionData Data { get; set; } = new();
    }

    public class ConsumptionData
    {
        public List<ConsumptionRecord> ActiveData { get; set; } = new();

        public List<ConsumptionRecord> ModelledData { get; set; } = new();
    }
}