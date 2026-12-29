using System.Text.Json.Serialization;

namespace Waste_Extraction.Models
{
    public class EmissionRecord
    {

        [JsonPropertyName("fileId")]
        public int? fileId { get; set; }

        [JsonPropertyName("rowNumber")]
        public int? rowNumber { get; set; }

        [JsonPropertyName("nodeId")]
        public int? nodeId { get; set; }

        [JsonPropertyName("date")]
        public string? date { get; set; }
        [JsonPropertyName("marketbasedEmissionsCO2e")]
        public decimal? marketbasedEmissionsCO2e { get; set; }

        [JsonPropertyName("marketbasedEmissionsCO2eunits")]
        public string? marketbasedEmissionsCO2eunits { get; set; }

        [JsonPropertyName("efCO2")]
        public decimal? efCO2 { get; set; }

        [JsonPropertyName("tCO2")]
        public decimal? tCO2 { get; set; }

        [JsonPropertyName("efCH4")]
        public decimal? efCH4 { get; set; }

        [JsonPropertyName("tCH4")]
        public decimal? tCH4 { get; set; }

        [JsonPropertyName("defraRecycledEFCO2")]
        public decimal? defraRecycledEFCO2 { get; set; }

        [JsonPropertyName("defraVirginEFCO2")]
        public decimal? defraVirginEFCO2 { get; set; }

        [JsonPropertyName("defraRecycledtCO2e")]
        public decimal? defraRecycledtCO2e { get; set; }

        [JsonPropertyName("bcAvoidedEFCO2")]
        public decimal? bcAvoidedEFCO2 { get; set; }

        [JsonPropertyName("bcAvoidedtCO2e")]
        public decimal? bcAvoidedtCO2e { get; set; }

        [JsonPropertyName("bcRecyclingTreatmentEFCO2")]
        public decimal? bcRecyclingTreatmentEFCO2 { get; set; }

        [JsonPropertyName("bcIncinerationTreatmentEFCO2")]
        public decimal? bcIncinerationTreatmentEFCO2 { get; set; }

        [JsonPropertyName("bcTreatmenttCO2e")]
        public decimal? bcTreatmenttCO2e { get; set; }

        [JsonPropertyName("bcVirginEFCO2")]
        public decimal? bcVirginEFCO2 { get; set; }

        [JsonPropertyName("bcRecyclingEFCO2")]
        public decimal? bcRecyclingEFCO2 { get; set; }

        [JsonPropertyName("bcRecyclingtCO2e")]
        public decimal? bcRecyclingtCO2e { get; set; }

        [JsonPropertyName("defraMaterialConsumptionEFCO2")]
        public decimal? defraMaterialConsumptionEFCO2 { get; set; }

        [JsonPropertyName("defraMaterialConsumptiontCO2e")]
        public decimal? defraMaterialConsumptiontCO2e { get; set; }

        [JsonPropertyName("totaltCO2e")]
        public decimal? totaltCO2e { get; set; }

        [JsonPropertyName("emissionsFactorSource")]
        public string? emissionsFactorSource { get; set; }

        [JsonPropertyName("publication")]
        public string? publication { get; set; }

        [JsonPropertyName("siteNameCommercial")]
        public string? siteNameCommercial { get; set; }

        [JsonPropertyName("marketbasedEmissionsFactorkgCO2units")]
        public decimal? marketbasedEmissionsFactorkgCO2units { get; set; }
    }
}