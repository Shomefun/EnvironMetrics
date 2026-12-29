using System.Text.Json.Serialization;


namespace Electricity_grid_extraction.Models
{
    public class DataSource
    {
        [JsonPropertyName("datasourceId")]
        public int DataSourceId { get; set; }

        [JsonPropertyName("datasourceName")]
        public string DataSourceName { get; set; } = string.Empty;

        [JsonPropertyName("nodeName")]
        public string NodeName { get; set; } = string.Empty;

        [JsonPropertyName("country")]
        public string Country { get; set; } = string.Empty;

        [JsonPropertyName("emissionType")]
        public string EmissionType { get; set; } = string.Empty;

        [JsonPropertyName("emissionFactorSource")]
        public string EmissionFactorSource { get; set; } = string.Empty;
    }
}