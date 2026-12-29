using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;


namespace Electricity_grid_extraction.Models
{
    public class FileRecord
    {
        [JsonPropertyName("fileId")]
        public int FileId { get; set; }

        [JsonPropertyName("nodeId")]
        public int NodeId { get; set; }

        [JsonPropertyName("datasourceId")]
        public int DataSourceId { get; set; }

        [JsonPropertyName("fileName")]
        public string FileName { get; set; } = string.Empty;

        [JsonPropertyName("activityType")]
        public string ActivityType { get; set; } = string.Empty;

        [JsonPropertyName("fromDate")]
        public string? FromDate { get; set; }

        [JsonPropertyName("toDate")]
        public string? ToDate { get; set; }

        [JsonPropertyName("dateUpdated")]
        public DateTime? DateUpdated { get; set; }

        [JsonPropertyName("fileStatus")]
        public string FileStatus { get; set; } = string.Empty;
    }
}
