using System.Text.Json.Serialization;

namespace Master_Table_Extraction.Models
{
    public class Node
    {
        [JsonPropertyName("nodeId")]
        public int NodeId { get; set; }

        [JsonPropertyName("nodeName")]
        public string? NodeName { get; set; }

        [JsonPropertyName("startDate")]
        public string? StartDate { get; set; }

        [JsonPropertyName("endDate")]
        public string? EndDate { get; set; }

        [JsonPropertyName("city")]
        public string? City { get; set; }

        [JsonPropertyName("location")]
        public string? Location { get; set; }

        [JsonPropertyName("postcode")]
        public string? PostCode { get; set; }

        [JsonPropertyName("nodeLabels")]
        public List<string>? NodeLabels { get; set; }
    }
}