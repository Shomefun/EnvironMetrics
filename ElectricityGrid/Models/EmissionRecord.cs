using System;
using System.Text.Json.Serialization;

namespace Electricity_grid_extraction.Models
{
    public class EmissionRecord
    {
        public int? nodeId { get; set; }
        public string? nodeName { get; set; }
        public string? nodeReference { get; set; }
        public string? dataSourceName { get; set; }
        public string? estimationCategory { get; set; }

        public DateTime? date { get; set; }

        public long? fileId { get; set; }
        public int? rowNumber { get; set; }

        [JsonConverter(typeof(NumberToStringConverter))]
        public string? scope { get; set; }

        [JsonConverter(typeof(NumberToStringConverter))]
        public string? scope3 { get; set; }

        public decimal? marketbasedEmissionsCO2e { get; set; }
        public string? marketbasedEmissionsCO2eunits { get; set; }

        public string? gridElectricityType { get; set; }
        public string? dataQuality { get; set; }
        public string? mpans { get; set; }

        public decimal? climateChangeLevyCCL { get; set; }
        public decimal? crcCost { get; set; }
        public decimal? cost { get; set; }

        public string? currency { get; set; }
        public string? tagIdentifier { get; set; }
        public string? evidenceSourceDocument { get; set; }
        public string? instrumentType { get; set; }

        public decimal? marketbasedEmissionsFactorkgCO2units { get; set; }

        public decimal? efCO2 { get; set; }
        public decimal? tCO2 { get; set; }
        public decimal? efCH4 { get; set; }
        public decimal? tCH4 { get; set; }
        public decimal? efN2O { get; set; }
        public decimal? tN2O { get; set; }
        public decimal? tCO2e { get; set; }

        public decimal? supplyChainEFCO2 { get; set; }
        public decimal? sctCO2 { get; set; }

        public decimal? transmissionEFCO2 { get; set; }
        public decimal? transtCO2 { get; set; }

        public decimal? transmissionEFCH4 { get; set; }
        public decimal? transtCH4 { get; set; }

        public decimal? transmissionEFN2O { get; set; }
        public decimal? transtN2O { get; set; }

        public decimal? transmissionSCEFCO2 { get; set; }
        public decimal? transSCtCO2 { get; set; }

        public decimal? totalTCO2e { get; set; }

        public string? emissionsFactorSource { get; set; }
        public string? mappedFERAFactors { get; set; }
        public string? publication { get; set; }
        public string? gwp { get; set; }

        public decimal? totalMarketbasedtCO2e { get; set; }

        public string? residualMixEmissionsFactorSource { get; set; }
        public decimal? residualMixEF { get; set; }
        public decimal? residualMixTCO2e { get; set; }

        public string? comments { get; set; }
        public string? consumptionLabel { get; set; }

        public string DataType { get; set; } = string.Empty;
    }
}