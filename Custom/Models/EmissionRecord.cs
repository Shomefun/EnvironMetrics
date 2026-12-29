using System.Text.Json.Serialization;

namespace Custom_extraction.Models
{
    public class EmissionRecord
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

        [JsonPropertyName("evidenceSourceDocument")]
        public string evidenceSourceDocument { get; set; } = string.Empty;

        [JsonPropertyName("efCO2")]
        public decimal? efCO2 { get; set; }

        [JsonPropertyName("tCO2")]
        public decimal? tCO2 { get; set; }

        [JsonPropertyName("efCH4")]
        public decimal? efCH4 { get; set; }

        [JsonPropertyName("tCH4")]
        public decimal? tCH4 { get; set; }

        [JsonPropertyName("efN2O")]
        public decimal? efN2O { get; set; }

        [JsonPropertyName("tN2O")]
        public decimal? tN2O { get; set; }

        [JsonPropertyName("scEFCO2")]
        public decimal? scEFCO2 { get; set; }

        [JsonPropertyName("sctCO2")]
        public decimal? sctCO2 { get; set; }

        [JsonPropertyName("tdEFCO2")]
        public decimal? tdEFCO2 { get; set; }

        [JsonPropertyName("tdtCO2")]
        public decimal? tdtCO2 { get; set; }

        [JsonPropertyName("tdEFCH4")]
        public decimal? tdEFCH4 { get; set; }

        [JsonPropertyName("tdtCH4")]
        public decimal? tdtCH4 { get; set; }

        [JsonPropertyName("tdEFN2O")]
        public decimal? tdEFN2O { get; set; }

        [JsonPropertyName("tdtN2O")]
        public decimal? tdtN2O { get; set; }

        [JsonPropertyName("scTDEFCO2")]
        public decimal? scTDEFCO2 { get; set; }

        [JsonPropertyName("scTDtCO2")]
        public decimal? scTDtCO2 { get; set; }

        [JsonPropertyName("outOfScopeEFCO2")]
        public decimal? outOfScopeEFCO2 { get; set; }

        [JsonPropertyName("outofscopetCO2")]
        public decimal? outofscopetCO2 { get; set; }

        [JsonPropertyName("mbEFCO2")]
        public decimal? mbEFCO2 { get; set; }

        [JsonPropertyName("mbtCO2")]
        public decimal? mbtCO2 { get; set; }

        [JsonPropertyName("mbEFCH4")]
        public decimal? mbEFCH4 { get; set; }

        [JsonPropertyName("mbtCH4")]
        public decimal? mbtCH4 { get; set; }

        [JsonPropertyName("mbEFN2O")]
        public decimal? mbEFN2O { get; set; }

        [JsonPropertyName("mbtN2O")]
        public decimal? mbtN2O { get; set; }

        [JsonPropertyName("mbSCEFCO2")]
        public decimal? mbSCEFCO2 { get; set; }

        [JsonPropertyName("mbSCtCO2")]
        public decimal? mbSCtCO2 { get; set; }

        [JsonPropertyName("mbTDEFCO2")]
        public decimal? mbTDEFCO2 { get; set; }

        [JsonPropertyName("mbTDtCO2")]
        public decimal? mbTDtCO2 { get; set; }

        [JsonPropertyName("mbSCTDEFCO2")]
        public decimal? mbSCTDEFCO2 { get; set; }

        [JsonPropertyName("mbSCTDtCO2")]
        public decimal? mbSCTDtCO2 { get; set; }

        [JsonPropertyName("mbOutOfScopeEFCO2")]
        public decimal? mbOutOfScopeEFCO2 { get; set; }

        [JsonPropertyName("mbOutOfScopetCO2")]
        public decimal? mbOutOfScopetCO2 { get; set; }

        [JsonPropertyName("emissionsFactorSource")]
        public string emissionsFactorSource { get; set; } = string.Empty;

        [JsonPropertyName("gwp")]
        public string gwp { get; set; } = string.Empty;
    }
}