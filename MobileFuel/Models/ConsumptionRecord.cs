namespace MobileFuel_extraction.Models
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

        //public decimal? DistanceConvertedProratedAmount { get; set; }
        public decimal? Distance { get; set; }

        public string DistanceUnits { get; set; } = string.Empty;

        //public decimal? DistanceAsLoadedProrated { get; set; }

        public string Biofuel { get; set; } = string.Empty;

        public decimal? PassengerDistance { get; set; }

        public int? NumberOfPassengers { get; set; }

        public decimal? GoodsVehicleWeight { get; set; }

        public string PercentageLaden { get; set; } = string.Empty;

        public DateTime? DepartureDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public string JourneyType { get; set; } = string.Empty;

        public string FromCity { get; set; } = string.Empty;

        public string ToCity { get; set; } = string.Empty;

        public string FromPostcodeZipcode { get; set; } = string.Empty;

        public string ToPostcodeZipcode { get; set; } = string.Empty;

        public string FromCountryCode { get; set; } = string.Empty;

        public string ToCountryCode { get; set; } = string.Empty;

        public string TagIdentifier { get; set; } = string.Empty;

        public string JourneyPurpose { get; set; } = string.Empty;

        public string VehicleIdentifier { get; set; } = string.Empty;

        public decimal? Cost { get; set; }

        public string Currency { get; set; } = string.Empty;

        public string EvidenceSourceDocument { get; set; } = string.Empty;

        public string InstrumentType { get; set; } = string.Empty;
    }
}