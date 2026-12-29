namespace Water_extraction.Models;

public class EmissionRecord
{
    public int? FileId { get; set; }
    public int? RowNumber { get; set; }
    public string? NodeReference { get; set; }
    public string? Date { get; set; }

    public decimal? MarketbasedEmissionsFactorkgCO2units { get; set; }
    public decimal? MarketbasedEmissionsCO2e { get; set; }
    public string? MarketbasedEmissionsCO2eunits { get; set; }

    public decimal? EfCO2 { get; set; }
    public decimal? tCO2e { get; set; }

    public string? EmissionsFactorSource { get; set; }
    public string? Publication { get; set; }
    public string? DataType { get; set; }
}