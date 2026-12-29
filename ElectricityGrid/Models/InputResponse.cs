
namespace Electricity_grid_extraction.Models;

public class InputResponse
{
    public bool IsSuccess { get; set; }

    public InputData Data { get; set; } = new();
}

public class InputData
{
    public PagedInputFiles PagedInputFiles { get; set; } = new();
}

public class PagedInputFiles
{
    public List<InputRecord> Data { get; set; } = new();

    public int TotalRows { get; set; }
}