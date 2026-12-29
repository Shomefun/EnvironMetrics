namespace Fugitives_Extraction.Models
{
    public class ConsumptionRecord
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

        public decimal? Consumption { get; set; }

        public string ConsumptionUnits { get; set; }

        public string Comments { get; set; }

        public string ActivityType { get; set; }

        public string TypeOfEquipment { get; set; }

        public decimal? NumberOfUnits { get; set; }

        public decimal? EquipmentChargeCapacity { get; set; }

        public string EquipmentChargeCapacityUnits { get; set; }

        public decimal? ChargeRefrigerantAmount { get; set; }

        public string ChargeRefrigerantAmountUnits { get; set; }

        public decimal? ServicingRefrigerantAmount { get; set; }

        public string ServicingRefrigerantAmountUnits { get; set; }

        public decimal? RecoveredRefrigerantAmount { get; set; }

        public string RecoveredRefrigerantAmountUnits { get; set; }

        public string ComplianceCompleted { get; set; }


        public string DataQuality { get; set; }

        public string SystemID { get; set; }

        public string MeterID { get; set; }

        public decimal? Cost { get; set; }

        public string Currency { get; set; }

        public string TagIdentifier { get; set; }

        public string EvidenceSourceDocument { get; set; }

        public string InstrumentType { get; set; }

        public string DataType { get; set; }
    }
}