namespace Electricity_grid_extraction.Models
{
    public class ElectricityGridSqlStatus
    {
        public int FileId { get; set; }

        public int NodeId { get; set; }

        public string Status { get; set; } = "";

        public int RowCount { get; set; }

        public string Error { get; set; } = "";

        public DateTime LastUpdated { get; set; }
    }
}
