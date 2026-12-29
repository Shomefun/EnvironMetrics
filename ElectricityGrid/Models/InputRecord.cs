namespace Electricity_grid_extraction.Models
{
    public class InputRecord
    {
        public int FileId { get; set; }

        public int RowNumber { get; set; }

        public string FieldName { get; set; } = string.Empty;

        public string StringValue { get; set; } = string.Empty;

        public decimal? DecimalValue { get; set; }

        public long? IntegerValue { get; set; }

        public string DateValue { get; set; } = string.Empty;
    }
}