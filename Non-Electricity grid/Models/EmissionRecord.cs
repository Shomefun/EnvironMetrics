using System.Text.Json.Serialization;

namespace Non_electricity_extraction.Models
{
    public class EmissionRecord
    {
        public string? DataType { get; set; }

        public int? nodeId { get; set; }
        public string? nodeName { get; set; }
        public string? nodeReference { get; set; }
        public string? dataSourceName { get; set; }

        public string? estimationCategory { get; set; }

        public DateTime? date { get; set; }

        public int? fileId { get; set; }
        public int? rowNumber { get; set; }

        public int? scope { get; set; }
        public int? scope3 { get; set; }

        public string? electricityNonGridType { get; set; }

        public string? meterSerialNumber { get; set; }

        public decimal? cost { get; set; }
        public string? currency { get; set; }

        public string? tagIdentifier { get; set; }
        public string? evidenceSourceDocument { get; set; }
        public string? instrumentType { get; set; }

        public string? marketbasedEmissionsFactorkgCO2units { get; set; }
        public decimal? marketbasedEmissionsCO2e { get; set; }
        public string? marketbasedEmissionsCO2eunits { get; set; }

        public decimal? efCO2 { get; set; }
        public decimal? tCO2 { get; set; }

        public decimal? efCH4 { get; set; }
        public decimal? tCH4 { get; set; }

        public decimal? efN2O { get; set; }
        public decimal? tN2O { get; set; }

        public decimal? tCO2e { get; set; }

        public decimal? biofuelEFCO2 { get; set; }
        public decimal? biofueltCO2e { get; set; }

        public decimal? outofScopeEFCO2 { get; set; }
        public decimal? outofScopetCO2e { get; set; }

        public decimal? supplyChainEFCO2 { get; set; }
        public decimal? supplyChaintCO2e { get; set; }

        public decimal? biofuelSCEFCO2 { get; set; }
        public decimal? biofuelSCtCO2e { get; set; }

        public decimal? totaltCO2e { get; set; }

        public string? emissionsFactorSource { get; set; }

        public string? publication { get; set; }

        public string? gwp { get; set; }


        public string? comments { get; set; }

        public string? consumptionLabel { get; set; }
    }
}