namespace Non_electricity_extraction.Models;

public class InputRecord
{
    public int FileId { get; set; }

    public int RowNumber { get; set; }

    public int ColNumber { get; set; }

    public int FieldId { get; set; }

    public int NodeId { get; set; }

    public int DataSourceId { get; set; }

    public int? IntegerValue { get; set; }

    public decimal? DecimalValue { get; set; }

    public string? StringValue { get; set; }

    public DateTime? DateValue { get; set; }

    public string? FieldName { get; set; }

    public string? FieldDescription { get; set; }

    public int? ValueType { get; set; }

    public int? Category { get; set; }

    public string? Selector { get; set; }

    public bool BreakDownEmission { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }
}