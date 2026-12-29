//using ClosedXML.Excel;
//using Electricity_grid_extraction.Models;

//namespace Electricity_grid_extraction.Helpers
//{
//    public static class FileExcelReader
//    {
//        public static List<FileRecord> ReadFiles(string filePath)
//        {
//            var files = new List<FileRecord>();

//            using var workbook = new XLWorkbook(filePath);

//            var ws = workbook.Worksheet("Files");

//            var rows = ws.RowsUsed().Skip(1);

//            foreach (var row in rows)
//            {
//                files.Add(new FileRecord
//                {
//                    FileId = row.Cell(1).GetValue<int>(),
//                    NodeId = row.Cell(2).GetValue<int>(),
//                    DataSourceId = row.Cell(3).GetValue<int>(),
//                    FileName = row.Cell(4).GetValue<string>(),
//                    ActivityType = row.Cell(5).GetValue<string>(),
//                    FromDate = row.Cell(6).GetValue<string>(),
//                    ToDate = row.Cell(7).GetValue<string>(),
//                    FileStatus = row.Cell(9).GetValue<string>()
//                });
//            }

//            return files;
//        }

//        //Node reader
//        public static List<Node> ReadNodes(string filePath)
//        {
//            var nodes = new List<Node>();

//            using var workbook = new XLWorkbook(filePath);

//            var ws = workbook.Worksheet("Nodes");

//            foreach (var row in ws.RowsUsed().Skip(1))
//            {
//                nodes.Add(new Node
//                {
//                    NodeId = row.Cell(1).GetValue<int>(),
//                    NodeName = row.Cell(2).GetString(),
                   
//                });
//            }

//            return nodes;
//        }

//        // Input reader
//        // Input read
//        public static List<InputRecord>
//    ReadInput(string filePath)
//        {
//            var rows = new List<InputRecord>();

//            using var workbook =
//                new XLWorkbook(filePath);

//            var ws =
//                workbook.Worksheet("Input");

//            foreach (var row in ws.RowsUsed().Skip(1))
//            {
//                rows.Add(new InputRecord
//                {
//                    FileId =
//                        row.Cell(1).GetValue<int>(),

//                    RowNumber =
//                        row.Cell(2).GetValue<int>(),

//                    FieldName =
//                        row.Cell(3).GetValue<string>(),

//                    StringValue =
//                        row.Cell(4).GetValue<string>(),

//                    DecimalValue =
//                        row.Cell(5).GetValue<decimal?>(),

//                    IntegerValue =
//                        row.Cell(6).GetValue<int?>(),

//                    DateValue =
//    row.Cell(7).GetString()
//                });
//            }

//            return rows;
//        }

//        //Emission reader
//        public static List<EmissionRecord> ReadElectricityGridEmission(
//    string filePath)
//        {
//            var rows = new List<EmissionRecord>();

//            if (!File.Exists(filePath))
//            {
//                Console.WriteLine($"Missing file: {filePath}");
//                return rows;
//            }

//            using var workbook = new XLWorkbook(filePath);
//            var ws = workbook.Worksheet("Emission");

//            var headers = ws.Row(1).CellsUsed()
//                .ToDictionary(
//                    c => c.GetString().Trim(),
//                    c => c.Address.ColumnNumber,
//                    StringComparer.OrdinalIgnoreCase);

//            string GetValue(IXLRow row, string column)
//            {
//                if (!headers.TryGetValue(column, out int col))
//                    return "";

//                return row.Cell(col).GetString().Trim();
//            }

//            decimal? GetDecimal(IXLRow row, string column)
//            {
//                string value = GetValue(row, column);

//                if (string.IsNullOrWhiteSpace(value))
//                    return null;

//                if (decimal.TryParse(
//                    value,
//                    System.Globalization.NumberStyles.Float,
//                    System.Globalization.CultureInfo.InvariantCulture,
//                    out decimal result))
//                    return result;

//                throw new FormatException(
//                    $"Invalid decimal at row {row.RowNumber()}, column {column}: {value}");
//            }

//            int? GetInt(IXLRow row, string column)
//            {
//                string value = GetValue(row, column);

//                if (string.IsNullOrWhiteSpace(value))
//                    return null;

//                if (int.TryParse(value, out int result))
//                    return result;

//                throw new FormatException(
//                    $"Invalid integer at row {row.RowNumber()}, column {column}: {value}");
//            }

//            long? GetLong(IXLRow row, string column)
//            {
//                string value = GetValue(row, column);

//                if (string.IsNullOrWhiteSpace(value))
//                    return null;

//                if (long.TryParse(value, out long result))
//                    return result;

//                throw new FormatException(
//                    $"Invalid long value at row {row.RowNumber()}, column {column}: {value}");
//            }

//            DateTime? GetDate(IXLRow row, string column)
//            {
//                if (!headers.TryGetValue(column, out int col))
//                    return null;

//                var cell = row.Cell(col);

//                if (cell.IsEmpty())
//                    return null;

//                if (cell.TryGetValue<DateTime>(out var date))
//                    return date.Date;

//                string value = cell.GetString().Trim();

//                if (string.IsNullOrWhiteSpace(value))
//                    return null;

//                if (DateTime.TryParse(
//                    value,
//                    System.Globalization.CultureInfo.GetCultureInfo("en-US"),
//                    System.Globalization.DateTimeStyles.None,
//                    out date))
//                    return date.Date;

//                throw new FormatException(
//                    $"Invalid date at row {row.RowNumber()}, column {column}: {value}");
//            }

//            foreach (var row in ws.RowsUsed().Skip(1))
//            {
//                var item = new EmissionRecord
//                {
//                    nodeId = GetInt(row, "nodeId"),
//                    nodeName = GetValue(row, "nodeName"),
//                    nodeReference = GetValue(row, "nodeReference"),
//                    dataSourceName = GetValue(row, "dataSourceName"),
//                    estimationCategory = GetValue(row, "estimationCategory"),

//                    date = GetDate(row, "date"),
//                    fileId = GetLong(row, "fileId"),
//                    rowNumber = GetInt(row, "rowNumber"),

//                    scope = GetValue(row, "scope"),
//                    scope3 = GetValue(row, "scope3"),

//                    marketbasedEmissionsCO2e =
//                        GetDecimal(row, "marketbasedEmissionsCO2e"),

//                    marketbasedEmissionsCO2eunits =
//                        GetValue(row, "marketbasedEmissionsCO2eunits"),

//                    gridElectricityType = GetValue(row, "gridElectricityType"),
//                    dataQuality = GetValue(row, "dataQuality"),
//                    mpans = GetValue(row, "mpans"),

//                    climateChangeLevyCCL =
//                        GetDecimal(row, "climateChangeLevyCCL"),

//                    crcCost = GetDecimal(row, "crcCost"),
//                    cost = GetDecimal(row, "cost"),

//                    currency = GetValue(row, "currency"),
//                    tagIdentifier = GetValue(row, "tagIdentifier"),

//                    evidenceSourceDocument =
//                        GetValue(row, "evidenceSourceDocument"),

//                    instrumentType = GetValue(row, "instrumentType"),

//                    marketbasedEmissionsFactorkgCO2units =
//                        GetDecimal(row, "marketbasedEmissionsFactorkgCO2units"),

//                    efCO2 = GetDecimal(row, "efCO2"),
//                    tCO2 = GetDecimal(row, "tCO2"),
//                    efCH4 = GetDecimal(row, "efCH4"),
//                    tCH4 = GetDecimal(row, "tCH4"),
//                    efN2O = GetDecimal(row, "efN2O"),
//                    tN2O = GetDecimal(row, "tN2O"),
//                    tCO2e = GetDecimal(row, "tCO2e"),

//                    supplyChainEFCO2 = GetDecimal(row, "supplyChainEFCO2"),
//                    sctCO2 = GetDecimal(row, "sctCO2"),

//                    transmissionEFCO2 = GetDecimal(row, "transmissionEFCO2"),
//                    transtCO2 = GetDecimal(row, "transtCO2"),

//                    transmissionEFCH4 = GetDecimal(row, "transmissionEFCH4"),
//                    transtCH4 = GetDecimal(row, "transtCH4"),

//                    transmissionEFN2O = GetDecimal(row, "transmissionEFN2O"),
//                    transtN2O = GetDecimal(row, "transtN2O"),

//                    transmissionSCEFCO2 =
//                        GetDecimal(row, "transmissionSCEFCO2"),

//                    transSCtCO2 = GetDecimal(row, "transSCtCO2"),

//                    totalTCO2e = GetDecimal(row, "totaltCO2e"),

//                    emissionsFactorSource =
//                        GetValue(row, "emissionsFactorSource"),

//                    mappedFRAFactors =
//                        GetValue(row, "mappedFERAfactors"),

//                    publication = GetValue(row, "publication"),
//                    gwp = GetValue(row, "gwp"),

//                    totalMarketbasedtCO2e =
//                        GetDecimal(row, "totalMarketbasedtCO2e"),

//                    residualMixEmissionsFactorSource =
//                        GetValue(row, "residualMixEmissionsFactorSource"),

//                    residualMixEF = GetDecimal(row, "residualMixEF"),

//                    residualMixTCO2e =
//                        GetDecimal(row, "residualMixtCO2e"),

//                    comments = GetValue(row, "comments"),
//                    consumptionLabel = GetValue(row, "consumptionLabel")
//                };

//                if (!item.fileId.HasValue ||
//                    !item.rowNumber.HasValue ||
//                    !item.date.HasValue)
//                {
//                    throw new FormatException(
//                        $"Missing FileId, RowNumber or Date at Excel row {row.RowNumber()}");
//                }

//                rows.Add(item);
//            }

//            return rows;
//        }
//    }
//}