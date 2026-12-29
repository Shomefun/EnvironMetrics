namespace Water_extraction.Models
{
    public class ConsumptionRecord
    {
        public int NodeId { get; set; }

        public string NodeName { get; set; } = string.Empty;

        public string NodeReference { get; set; } = string.Empty;

        public string DataSourceName { get; set; } = string.Empty;

        public string EstimationCategory { get; set; } = string.Empty;

        // Keep as string because API returns string
        // and SQL column is VARCHAR(50)
        public string Date { get; set; } = string.Empty;

        public int FileId { get; set; }

        public int RowNumber { get; set; }

        public int Scope { get; set; }

        public string DataType { get; set; } = string.Empty;

        public string ConsumptionLabel { get; set; } = string.Empty;

        public decimal? Consumption { get; set; }

        public string ConsumptionUnits { get; set; } = string.Empty;

        public string Comments { get; set; } = string.Empty;

        public string MeterSerialNumber { get; set; } = string.Empty;

        public decimal? Cost { get; set; }

        public string Currency { get; set; } = string.Empty;

        public string EvidenceSourceDocument { get; set; } = string.Empty;

        public string InstrumentType { get; set; } = string.Empty;
    }
}