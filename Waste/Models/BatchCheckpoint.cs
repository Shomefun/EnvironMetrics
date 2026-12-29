namespace Waste_Extraction.Models
{
    public class BatchCheckpoint
    {
        public int BatchNumber { get; set; }

        public List<string> FileKeys { get; set; }
            = new List<string>();
    }
}