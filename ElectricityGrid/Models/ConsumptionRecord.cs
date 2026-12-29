using System;
using System.Text.Json.Serialization;

namespace Electricity_grid_extraction.Models
{
    public class ConsumptionRecord
    {
      
        [JsonPropertyName("nodeId")]
        public int? NodeId { get; set; }

        [JsonPropertyName("nodeName")]
        public string? NodeName { get; set; }

        [JsonPropertyName("nodeReference")]
        public string? NodeReference { get; set; }

        [JsonPropertyName("dataSourceName")]
        public string? DataSourceName { get; set; }

        [JsonPropertyName("estimationCategory")]
        public string? EstimationCategory { get; set; }

        [JsonPropertyName("date")]
        public DateOnly? Date { get; set; }

        [JsonPropertyName("fileId")]
        public int? FileId { get; set; }

        [JsonPropertyName("rowNumber")]
        public int? RowNumber { get; set; }

        [JsonPropertyName("scope")]
        public int? Scope { get; set; }

        [JsonPropertyName("gridElectricityType")]
        public string? GridElectricityType { get; set; }

        [JsonPropertyName("consumption")]
        public decimal? Consumption { get; set; }

        [JsonPropertyName("consumptionUnits")]
        public string? ConsumptionUnits { get; set; }

        [JsonPropertyName("electricitySold")]
        public decimal? ElectricitySold { get; set; }

        [JsonPropertyName("electricitySoldUnits")]
        public string? ElectricitySoldUnits { get; set; }

        [JsonPropertyName("dataQuality")]
        public string? DataQuality { get; set; }

        [JsonPropertyName("mpans")]
        public string? MPANs { get; set; }

        [JsonPropertyName("climateChangeLevyCCL")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string? ClimateChangeLevyCCL { get; set; }

        [JsonPropertyName("crcCost")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string? CRCCost { get; set; }

        [JsonPropertyName("cost")]
        public decimal? Cost { get; set; }

        [JsonPropertyName("currency")]
        public string? Currency { get; set; }

        [JsonPropertyName("tagIdentifier")]
        public string? TagIdentifier { get; set; }

        [JsonPropertyName("evidenceSourceDocument")]
        public string? EvidenceSourceDocument { get; set; }

        [JsonPropertyName("instrumentType")]
        public string? InstrumentType { get; set; }

        [JsonPropertyName("consumptionLabel")]
        public string? ConsumptionLabel { get; set; }

        public string DataType { get; set; } = string.Empty;
    }
}