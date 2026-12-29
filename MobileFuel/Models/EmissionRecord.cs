namespace MobileFuel_extraction.Models
{
    public class EmissionRecord
    {
        public int FileId { get; set; }

        public int RowNumber { get; set; }

        public string NodeReference { get; set; } = string.Empty;

        public string Date { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty;

        public decimal? ModelgCO2ekm { get; set; }
        public decimal? MarketbasedEmissionsCO2e { get; set; }
        public string MarketbasedEmissionsCO2eUnits { get; set; } = string.Empty;

       public decimal? MarketbasedEmissionsFactorkgCO2units { get; set; }

      public decimal? EfCO2 { get; set; }
        public decimal? TCO2 { get; set; }

        public decimal? EfCH4 { get; set; }
        public decimal? TCH4 { get; set; }

        public decimal? EfN2O { get; set; }
        public decimal? TN2O { get; set; }

        public decimal? TCO2e { get; set; }

        public decimal? BiofuelEFCO2 { get; set; }
        public decimal? BiofuelTCO2e { get; set; }

        public decimal? OutOfScopeEFCO2 { get; set; }
        public decimal? OutOfScopeTCO2e { get; set; }

        public decimal? SupplyChainEFCO2 { get; set; }
        public decimal? SupplyChainTCO2e { get; set; }

        public decimal? BiofuelSCEFCO2 { get; set; }
        public decimal? BiofuelSCTCO2e { get; set; }

        public decimal? ProductionSCEFCO2 { get; set; }
        public decimal? ProductionSCTCO2e { get; set; }

        public decimal? TransmissionEFCO2 { get; set; }
        public decimal? TransTCO2 { get; set; }

        public decimal? TransmissionEFCH4 { get; set; }
        public decimal? TransTCH4 { get; set; }

        public decimal? TransmissionEFN2O { get; set; }
        public decimal? TransTN2O { get; set; }

        public decimal? TransmissionSCEFCO2 { get; set; }
        public decimal? TransSCTCO2 { get; set; }

        public decimal? ElectricityEFCO2 { get; set; }
        public decimal? ElectricityTCO2 { get; set; }

        public decimal? ElectricityEFCH4 { get; set; }
        public decimal? ElectricityTCH4 { get; set; }

        public decimal? ElectricityEFN2O { get; set; }
        public decimal? ElectricityTN2O { get; set; }

        public decimal? TotalTCO2e { get; set; }

        public string EmissionsFactorSource { get; set; } = string.Empty;
        public string MappedFERAFactors { get; set; } = string.Empty;
        public string Publication { get; set; } = string.Empty;
        public string GWP { get; set; } = string.Empty;
    }
}