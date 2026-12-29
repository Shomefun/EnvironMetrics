using System.Text.Json.Serialization;

namespace Master_Table_Extraction.Models
{
    public class DataSource
    {
        public int DataSourceId { get; set; }
        public string? DataSourceName { get; set; }
        public string? NodeName { get; set; }
        public string? Country { get; set; }
        public string? EmissionType { get; set; }
        public string? EmissionFactorSource { get; set; }

        public DataSourceAdditionalInfo? AdditionalInfo { get; set; }

        public int? ParentNodeId => AdditionalInfo?.ParentNodeId;
        public string? ParentReferenceNumber => AdditionalInfo?.ParentReferenceNumber;
        public int? Scope => AdditionalInfo?.Scope;
        public int? GHGScope3Category => AdditionalInfo?.GhgScope3Category;
    }

    public class DataSourceAdditionalInfo
    {
        public int? ParentNodeId { get; set; }
        public string? ParentReferenceNumber { get; set; }
        public int? Scope { get; set; }
        public int? GhgScope3Category { get; set; }
    }
}