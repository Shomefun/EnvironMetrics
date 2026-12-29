using System.Text.Json.Serialization;

namespace Stationary_Fuel_extraction.Models
{
    public class EmissionRecord
    {
        [JsonPropertyName("dataType")]
        public string DataType { get; set; }

        [JsonPropertyName("nodeId")]
        public long NodeId { get; set; }

        [JsonPropertyName("nodeName")]
        public string NodeName { get; set; }

        [JsonPropertyName("nodeReference")]
        public string NodeReference { get; set; }

        [JsonPropertyName("dataSourceName")]
        public string DataSourceName { get; set; }

        [JsonPropertyName("estimationCategory")]
        public string EstimationCategory { get; set; }

        [JsonPropertyName("date")]
        public string Date { get; set; }

        [JsonPropertyName("fileId")]
        public long FileId { get; set; }

        [JsonPropertyName("rowNumber")]
        public long RowNumber { get; set; }

        [JsonPropertyName("scope")]
        public int Scope { get; set; }

        [JsonPropertyName("scope3")]
        public int? Scope3 { get; set; }

        [JsonPropertyName("marketbasedEmissionsCO2e")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public decimal? MarketbasedEmissionsCO2e { get; set; }

        [JsonPropertyName("marketbasedEmissionsCO2eunits")]
        public string? MarketbasedEmissionsCO2eunits { get; set; }

        [JsonPropertyName("marketbasedEmissionsFactorkgCO2units")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public decimal? MarketbasedEmissionsFactorkgCO2units { get; set; }

        [JsonPropertyName("fuelType")]
        public string FuelType { get; set; } = "";

        [JsonPropertyName("biofuel")]
        public string? Biofuel { get; set; }

        [JsonPropertyName("systemID")]
        public string? SystemID { get; set; }

        [JsonPropertyName("mprn")]
        public string? Mprn { get; set; }

        [JsonPropertyName("climateChangeLevyCCL")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public decimal? ClimateChangeLevyCCL { get; set; }

        [JsonPropertyName("crcCost")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public decimal? CrcCost { get; set; }

        [JsonPropertyName("tagIdentifier")]
        public string? TagIdentifier { get; set; }

        [JsonPropertyName("evidenceSourceDocument")]
        public string? EvidenceSourceDocument { get; set; }

        [JsonPropertyName("instrumentType")]
        public string? InstrumentType { get; set; }

        [JsonPropertyName("efCO2")]
        public decimal? EfCO2 { get; set; }

        [JsonPropertyName("tCO2")]
        public decimal? TCO2 { get; set; }

        [JsonPropertyName("efCH4")]
        public decimal? EfCH4 { get; set; }

        [JsonPropertyName("tCH4")]
        public decimal? TCH4 { get; set; }

        [JsonPropertyName("efN2O")]
        public decimal? EfN2O { get; set; }

        [JsonPropertyName("tN2O")]
        public decimal? TN2O { get; set; }

        [JsonPropertyName("tCO2e")]
        public decimal? TCO2e { get; set; }

        [JsonPropertyName("biofuelEFCO2")]
        public decimal? BiofuelEFCO2 { get; set; }

        [JsonPropertyName("biofueltCO2e")]
        public decimal? BiofuelTCO2e { get; set; }

        [JsonPropertyName("outofScopeEFCO2")]
        public decimal? OutofScopeEFCO2 { get; set; }

        [JsonPropertyName("outofScopetCO2e")]
        public decimal? OutofScopeTCO2e { get; set; }

        [JsonPropertyName("supplyChainEFCO2")]
        public decimal? SupplyChainEFCO2 { get; set; }

        [JsonPropertyName("supplyChaintCO2e")]
        public decimal? SupplyChainTCO2e { get; set; }

        [JsonPropertyName("biofuelSCEFCO2")]
        public decimal? BiofuelSCEFCO2 { get; set; }

        [JsonPropertyName("biofuelSCtCO2e")]
        public decimal? BiofuelSCTCO2e { get; set; }

        [JsonPropertyName("totaltCO2e")]
        public decimal? TotalTCO2e { get; set; }

        [JsonPropertyName("emissionsFactorSource")]
        public string EmissionsFactorSource { get; set; }

        [JsonPropertyName("mappedFERAfactors")]
        public string? MappedFERAfactors { get; set; }

        [JsonPropertyName("publication")]
        public string Publication { get; set; }

        [JsonPropertyName("gwp")]
        public string Gwp { get; set; }

        [JsonPropertyName("consumptionLabel")]
        public string ConsumptionLabel { get; set; }

        public string? Modelled { get; set; }
    }
}