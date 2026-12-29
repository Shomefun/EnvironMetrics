using System.Text.Json.Serialization;

namespace Custom_extraction.Models
{
    public class ConsumptionRecord
    {
        public string DataType { get; set; } = string.Empty;

        [JsonPropertyName("fileId")]
        public int? fileId { get; set; }

        [JsonPropertyName("rowNumber")]
        public int? rowNumber { get; set; }

        [JsonPropertyName("nodeReference")]
        public string nodeReference { get; set; } = string.Empty;

        [JsonPropertyName("date")]
        public string date { get; set; } = string.Empty;

        [JsonPropertyName("customDatasourceUnit")]
        public string customDatasourceUnit { get; set; } = string.Empty;

        [JsonPropertyName("consumptionLabel")]
        public string consumptionLabel { get; set; } = string.Empty;

        [JsonPropertyName("consumption")]
        public decimal? consumption { get; set; }

        [JsonPropertyName("consumptionUnits")]
        public string consumptionUnits { get; set; } = string.Empty;

        [JsonPropertyName("comments")]
        public string comments { get; set; } = string.Empty;

        [JsonPropertyName("cost")]
        public decimal? cost { get; set; }

        [JsonPropertyName("currency")]
        public string currency { get; set; } = string.Empty;

        [JsonPropertyName("estimationCategory")]
        public string estimationCategory { get; set; } = string.Empty;
    }
}