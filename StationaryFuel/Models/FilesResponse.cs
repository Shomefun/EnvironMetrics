using Stationary_Fuel_extraction.Models;

namespace Stationary_Fuel_extraction.Models
{
    public class FilesResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public FilesContainer Data { get; set; } = new();
    }

    public class FilesContainer
    {
        public List<FileRecord> Data { get; set; } = new();

        public int TotalRows { get; set; }
    }
}