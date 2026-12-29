using System.Text.Json.Serialization;

namespace Non_electricity_extraction.Models
{
    public class ConsumptionRecord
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

            public decimal? electricityProduced { get; set; }
            public string? electricityProducedUnits { get; set; }

            public decimal? electricityConsumed { get; set; }
            public string? electricityConsumedUnits { get; set; }

            public decimal? electricitySold { get; set; }
            public string? electricitySoldUnits { get; set; }

            public decimal? saleValueforElectricity { get; set; }
            public string? electricitySaleCurrency { get; set; }

            public string? meterSerialNumber { get; set; }

        public decimal? subsidyROCFITreceivedCRCOnly { get; set; }

        public decimal? climateChangeLevyCCL { get; set; }

            public decimal? crcCost { get; set; }

            public decimal? cost { get; set; }
            public string? currency { get; set; }

            public string? tagIdentifier { get; set; }

            public string? evidenceSourceDocument { get; set; }

            public string? instrumentType { get; set; }

            public string? comments { get; set; }

            public string? consumptionLabel { get; set; }
        }
    }
