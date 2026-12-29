namespace Waste_Extraction.Models
{
    public class WasteInputStatus
    {
        public int FileId { get; set; }
        public int NodeId { get; set; }
        public string Status { get; set; } = "";
        public int RowCount { get; set; }
        public string FileName { get; set; } = "";
        public string Error { get; set; } = "";
    }

    public class WasteInputResult : WasteInputStatus
    {
    }
}