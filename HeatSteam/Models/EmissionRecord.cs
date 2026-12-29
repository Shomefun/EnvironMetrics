using System.Text.Json.Serialization;

namespace Heat_Steam.Models
{
    public class EmissionRecord
    {
        public int FileId { get; set; }

        public int RowNumber { get; set; }

        public string NodeReference { get; set; } = string.Empty;

        public string Date { get; set; } = string.Empty;

        [JsonPropertyName("fuelType")]
        public string? FuelType { get; set; }

        [JsonPropertyName("heatType")]
        public string? HeatType { get; set; }
        public string? MarketbasedEmissionsFactorkgCO2units { get; set; }
        public decimal? MarketbasedEmissionsCO2e { get; set; }
        public string? MarketbasedEmissionsCO2eunits { get; set; }
        public decimal? EfCO2 { get; set; }
        public decimal? TCO2 { get; set; }
        public decimal? EfCH4 { get; set; }
        public decimal? TCH4 { get; set; }
        public decimal? EfN2O { get; set; }
        public decimal? TN2O { get; set; }
        public decimal? TCO2e { get; set; }
        public decimal? BiofuelEFCO2 { get; set; }
        public decimal? BiofueltCO2 { get; set; }
        public decimal? OutofScopeEFCO2 { get; set; }
        public decimal? OutofScopetCO2 { get; set; }
        public decimal? SupplyChainEFCO2 { get; set; }
        public decimal? SupplyChainCO2 { get; set; }
        public decimal? BiofuelSCEFCO2 { get; set; }
        public decimal? BiofuelSCtCO2 { get; set; }
        public decimal? EfficiencySCEFCO2 { get; set; }
        public decimal? EfficiencySCtCO2 { get; set; }
        public decimal? Scope3TransEFCO2 { get; set; }
        public decimal? Scope3TranstCO2 { get; set; }
        public decimal? Scope3TransEFCH4 { get; set; }
        public decimal? Scope3TranstCH4 { get; set; }
        public decimal? Scope3TransEFNO2 { get; set; }
        public decimal? Scope3TranstNO2 { get; set; }
        public decimal? Scope3SCTransEFCO2 { get; set; }
        public decimal? Scope3SCTranstCO2 { get; set; }
        public decimal? TotaltCO2e { get; set; }
        public string? EmissionsFactorSource { get; set; }
        public string? MappedFERAfactors { get; set; }
        public string? Publication { get; set; }
        public string? Gwp { get; set; }
        public string DataType { get; set; } = string.Empty;
    }
}