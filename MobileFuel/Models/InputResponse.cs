namespace MobileFuel_extraction.Models
{
    public class InputResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public InputDataContainer Data { get; set; } = new();
    }

    public class InputDataContainer
    {
        public PagedInputFiles PagedInputFiles { get; set; } = new();
    }

    public class PagedInputFiles
    {
        public List<InputRecord> Data { get; set; } = new();

        public int TotalRows { get; set; }
    }
}