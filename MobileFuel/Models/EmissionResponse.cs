namespace MobileFuel_extraction.Models
{
    public class EmissionResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public EmissionData Data { get; set; } = new();
    }

    public class EmissionData
    {
        public List<EmissionRecord> ActiveData { get; set; } = new();

        public List<EmissionRecord> ModelledData { get; set; } = new();
    }
}