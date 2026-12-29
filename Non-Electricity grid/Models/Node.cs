using System.Text.Json.Serialization;

namespace  Non_electricity_extraction.Models
{
    public class Node
    {
        [JsonPropertyName("nodeId")]
        public int NodeId { get; set; }

        [JsonPropertyName("nodeName")]
        public string NodeName { get; set; } = string.Empty;

        [JsonPropertyName("startDate")]
        public string? StartDate { get; set; }

        [JsonPropertyName("endDate")]
        public string? EndDate { get; set; }

        [JsonPropertyName("city")]
        public string? City { get; set; }

        [JsonPropertyName("postcode")]
        public string? PostCode { get; set; }

        [JsonPropertyName("location")]
        public string? Location { get; set; }
    }
}