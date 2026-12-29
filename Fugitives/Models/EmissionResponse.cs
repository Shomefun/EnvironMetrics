namespace Fugitives_extraction.Models
{
    public class EmissionResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public FugitivesEmissionData Data { get; set; }
    }

    public class FugitivesEmissionData
    {
        public List<EmissionRecord> ActiveData { get; set; }

        public List<EmissionRecord> ModelledData { get; set; }
    }
}