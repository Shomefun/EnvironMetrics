using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace Electricity_grid_extraction.Models
{
    public class ConsumptionData
    {
        [JsonPropertyName("activeData")]
        public List<ConsumptionRecord> ActiveData { get; set; } = new();

        [JsonPropertyName("modelledData")]
        public JsonElement ModelledData { get; set; }
    }

    public class ConsumptionResponse
    {
        [JsonPropertyName("isSuccess")]
        public bool IsSuccess { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public ConsumptionData Data { get; set; } = new();
    }
}
