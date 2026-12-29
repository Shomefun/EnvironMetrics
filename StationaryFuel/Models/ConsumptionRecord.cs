namespace Stationary_Fuel_extraction.Models
{
     public class ConsumptionRecord
    {
        public int NodeId { get; set; }

        public string NodeName { get; set; } = "";

        public string NodeReference { get; set; } = "";

        public string DataSourceName { get; set; } = "";

        public string EstimationCategory { get; set; } = "";

        public string Date { get; set; } = "";

        public int FileId { get; set; }

        public int RowNumber { get; set; }

        public int Scope { get; set; }

        public int? Scope3 { get; set; }

        public string FuelType { get; set; } = "";

        public string ConsumptionLabel { get; set; } = "";

        public decimal? Consumption { get; set; }

        public string ConsumptionUnits { get; set; } = "";

        public string Comments { get; set; } = "";

        public decimal? Cost { get; set; }

        public string Currency { get; set; } = "";

        public string EvidenceSourceDocument { get; set; } = "";

        public string InstrumentType { get; set; } = "";

        public string TagIdentifier { get; set; } = "";

        public decimal? BiofuelPercentage { get; set; }

        public string SystemId { get; set; } = "";

        public string MPRN { get; set; } = "";

        public string? ClimateChangeLevyCCL { get; set; }

        public string? CRCCost { get; set; }

        public string? BreakDownValue { get; set; }

        public bool Modelled { get; set; }

        public string DataType { get; set; } = "";
    }
}