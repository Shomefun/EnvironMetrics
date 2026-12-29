using ClosedXML.Excel;
using Waste_Extraction.Models;

namespace Waste_Extraction.Helpers
{
    public static class FileExcelReader
    {
        public static List<FileRecord> ReadFiles(string filePath)
        {
            var files = new List<FileRecord>();

            using var workbook = new XLWorkbook(filePath);

            var ws = workbook.Worksheet("Files");

            var rows = ws.RowsUsed().Skip(1);

            foreach (var row in rows)
            {
                files.Add(new FileRecord
                {
                    FileId = row.Cell(1).GetValue<int>(),
                    NodeId = row.Cell(2).GetValue<int>(),
                    DataSourceId = row.Cell(3).GetValue<int>(),
                    FileName = row.Cell(4).GetValue<string>(),
                    ActivityType = row.Cell(5).GetValue<string>(),
                    FromDate = row.Cell(6).GetValue<string>(),
                    ToDate = row.Cell(7).GetValue<string>(),
                    FileStatus = row.Cell(9).GetValue<string>()
                });
            }

            return files;
        }

        //Node reader
        public static List<Node> ReadNodes(string filePath)
        {
            var nodes = new List<Node>();

            using var workbook = new XLWorkbook(filePath);

            var ws = workbook.Worksheet("Nodes");

            foreach (var row in ws.RowsUsed().Skip(1))
            {
                nodes.Add(new Node
                {
                    NodeId = row.Cell(1).GetValue<int>(),
                    NodeName = row.Cell(2).GetString(),
                   
                });
            }

            return nodes;
        }

     
        // Input read
        public static List<InputRecord>
    ReadInput(string filePath)
        {
            var rows = new List<InputRecord>();

            using var workbook =
                new XLWorkbook(filePath);

            var ws = workbook.Worksheet("Waste Inputs");

            foreach (var row in ws.RowsUsed().Skip(1))
            {
                rows.Add(new InputRecord
                {
                    FileId =
                        row.Cell(1).GetValue<int>(),

                    RowNumber =
                        row.Cell(2).GetValue<int>(),

                    FieldName =
                        row.Cell(3).GetValue<string>(),

                    StringValue =
                        row.Cell(4).GetValue<string>(),

                    DecimalValue =
                        row.Cell(5).GetValue<decimal?>(),

                    IntegerValue =
                        row.Cell(6).GetValue<int?>(),

                    DateValue =
                        row.Cell(7).GetValue<DateTime?>()
                });
            }

            return rows;
        }

        // consumption reader
        public static List<ConsumptionRecord> ReadConsumption(
     string filePath)
        {
            var rows = new List<ConsumptionRecord>();

            using var workbook = new XLWorkbook(filePath);

            var ws = workbook.Worksheet("Consumption");

            foreach (var row in ws.RowsUsed().Skip(1))
            {
                rows.Add(new ConsumptionRecord
                {
                    fileId = row.Cell(1).GetValue<int?>(),

                    rowNumber = row.Cell(2).GetValue<int?>(),

                    nodeReference =
                        row.Cell(3).GetValue<string>() ?? string.Empty,

                    date =
                        row.Cell(4).GetValue<string>() ?? string.Empty,

                    estimationCategory =
                        row.Cell(5).GetValue<string>() ?? string.Empty,

                    customDatasourceUnit =
                        row.Cell(6).GetValue<string>() ?? string.Empty,

                    consumptionLabel =
                        row.Cell(7).GetValue<string>() ?? string.Empty,

                    consumption =
                        row.Cell(8).GetValue<decimal?>(),

                    consumptionUnits =
                        row.Cell(9).GetValue<string>() ?? string.Empty,

                    comments =
                        row.Cell(10).GetValue<string>() ?? string.Empty,

                    cost =
                        row.Cell(11).GetValue<decimal?>(),

                    currency =
                        row.Cell(12).GetValue<string>() ?? string.Empty,

                    DataType =
                        row.Cell(13).GetValue<string>() ?? string.Empty
                });
            }

            return rows;
        }

        public static List<EmissionRecord> ReadWasteEmission(string filePath)
        {
            var records = new List<EmissionRecord>();

            using var workbook = new XLWorkbook(filePath);
            var ws = workbook.Worksheet("Waste Emission");

            var lastRow = ws.LastRowUsed();

            if (lastRow == null)
                return records;

            string GetText(int row, int col)
            {
                return ws.Cell(row, col).GetString();
            }

            decimal? GetDecimal(int row, int col)
            {
                string value = GetText(row, col);

                if (string.IsNullOrWhiteSpace(value))
                    return null;

                if (decimal.TryParse(
                    value,
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal result))
                {
                    return result;
                }

                throw new FormatException(
                    $"Invalid decimal at row {row}, column {col}: {value}");
            }

            int? GetInt(int row, int col)
            {
                string value = GetText(row, col);

                if (string.IsNullOrWhiteSpace(value))
                    return null;

                if (int.TryParse(value, out int result))
                    return result;

                throw new FormatException(
                    $"Invalid integer at row {row}, column {col}: {value}");
            }

            DateTime? GetDate(int row, int col)
            {
                var cell = ws.Cell(row, col);

                if (cell.IsEmpty())
                    return null;

                if (cell.TryGetValue<DateTime>(out var date))
                    return date;

                if (DateTime.TryParse(
                    cell.GetString(),
                    out date))
                {
                    return date;
                }

                throw new FormatException(
                    $"Invalid date at row {row}, column {col}");
            }

            for (int row = 2; row <= lastRow.RowNumber(); row++)
            {
                if (ws.Row(row).IsEmpty())
                    continue;

                var item = new EmissionRecord
                {
                    fileId = ws.Cell(row, 1).TryGetValue<int>(out var fileId)
    ? fileId : null,

                    rowNumber = ws.Cell(row, 2).TryGetValue<int>(out var rowNumber)
    ? rowNumber : null,

                    nodeId = ws.Cell(row, 3).TryGetValue<int>(out var nodeId)
    ? nodeId : null,

                    date = ws.Cell(row, 4).GetString(),


                    marketbasedEmissionsCO2e = GetDecimal(row, 5),
                    marketbasedEmissionsCO2eunits = GetText(row, 6),

                    efCO2 = GetDecimal(row, 7),
                    tCO2 = GetDecimal(row, 8),
                    efCH4 = GetDecimal(row, 9),
                    tCH4 = GetDecimal(row, 10),

                    defraRecycledEFCO2 = GetDecimal(row, 11),
                    defraVirginEFCO2 = GetDecimal(row, 12),
                    defraRecycledtCO2e = GetDecimal(row, 13),

                    bcAvoidedEFCO2 = GetDecimal(row, 14),
                    bcAvoidedtCO2e = GetDecimal(row, 15),

                    bcRecyclingTreatmentEFCO2 = GetDecimal(row, 16),
                    bcIncinerationTreatmentEFCO2 = GetDecimal(row, 17),
                    bcTreatmenttCO2e = GetDecimal(row, 18),

                    bcVirginEFCO2 = GetDecimal(row, 19),
                    bcRecyclingEFCO2 = GetDecimal(row, 20),
                    bcRecyclingtCO2e = GetDecimal(row, 21),

                    defraMaterialConsumptionEFCO2 = GetDecimal(row, 22),
                    defraMaterialConsumptiontCO2e = GetDecimal(row, 23),

                    totaltCO2e = GetDecimal(row, 24),

                    emissionsFactorSource = GetText(row, 25),
                    publication = GetText(row, 26),
                    siteNameCommercial = GetText(row, 27)
                };

                records.Add(item);
            }

            Console.WriteLine(
                $"Waste emission records read: {records.Count}");

            return records;
        }
    }
}