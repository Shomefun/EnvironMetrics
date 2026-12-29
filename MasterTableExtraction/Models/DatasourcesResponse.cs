namespace Master_Table_Extraction.Models
{
    public class DatasourcesResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public DatasourcesContainer Data { get; set; } = new();
    }

    public class DatasourcesContainer
    {
        public List<DataSource> Data { get; set; } = new();

        public PaginationInfo Pagination { get; set; } = new();
    }
}