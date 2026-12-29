using System.Collections.Generic;

namespace Fugitives_Extraction.Models
{
    public class ConsumptionResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public ConsumptionData Data { get; set; }
    }

    public class ConsumptionData
    {
        public List<ConsumptionRecord> ActiveData { get; set; }

        public List<ConsumptionRecord> ModelledData { get; set; }
    }
}