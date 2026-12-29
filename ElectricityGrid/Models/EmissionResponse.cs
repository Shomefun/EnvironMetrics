
namespace Electricity_grid_extraction.Models
{
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class EmissionData
    {
        [JsonPropertyName("activeData")]
        public List<EmissionRecord> ActiveData { get; set; } = new();

        [JsonPropertyName("modelledData")]
        public JsonElement ModelledData { get; set; }
    }

    public class EmissionResponse
    {
        [JsonPropertyName("isSuccess")]
        public bool IsSuccess { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public EmissionData Data { get; set; } = new();
    }
}