namespace Fugitives_extraction.Models
{
    public class EmissionRecord
    {
        // Common Fields
        public int NodeId { get; set; }
        public string NodeName { get; set; }
        public string NodeReference { get; set; }
        public string DataSourceName { get; set; }

        public string EstimationCategory { get; set; }

        public DateTime? Date { get; set; }

        public long? FileId { get; set; }

        public int? RowNumber { get; set; }

        public int? Scope { get; set; }

        public int? Scope3 { get; set; }

        // Mapping Sheet Fields

        public decimal? MarketBasedEmissionsCO2e { get; set; }

        public string MarketBasedEmissionsCO2eUnits { get; set; }

        public decimal? EfCO2e { get; set; }

        public decimal? TCO2e { get; set; }

        public string EmissionsFactorSource { get; set; }

        public string Publication { get; set; }

        public decimal? Gwp { get; set; }

        // Active / Modelled

        public string DataType { get; set; }
    }
}