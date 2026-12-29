namespace Master_Table_Extraction.Models
{
    public class NodesResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public NodesContainer Data { get; set; } = new();
    }

    public class NodesContainer
    {
        public List<Node> Data { get; set; } = new();

        public PaginationInfo Pagination { get; set; } = new();
    }

    public class PaginationInfo
    {
        public int Page { get; set; }

        public int PageSize { get; set; }

        public int Total { get; set; }

        public int TotalPages { get; set; }
    }
}