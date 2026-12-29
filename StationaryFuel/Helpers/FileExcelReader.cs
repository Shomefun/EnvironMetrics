//using ClosedXML.Excel;
//using Stationary_Fuel_extraction.Models;
//using System.Text.Json;

//namespace Stationary_Fuel_extraction.Helpers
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

//        // Consumption Reader
//        public static List<ConsumptionRecord>
//    ReadConsumption(string filePath)
//        {
//            var rows = new List<ConsumptionRecord>();

//            using var workbook =
//                new XLWorkbook(filePath);

//            var ws =
//                workbook.Worksheet("Consumption");

//            foreach (var row in ws.RowsUsed().Skip(1))
//            {
//                rows.Add(new ConsumptionRecord
//                {
//                    NodeId = row.Cell(1).GetValue<int>(),
//                    NodeName = row.Cell(2).GetValue<string>(),
//                    NodeReference = row.Cell(3).GetValue<string>(),
//                    DataSourceName = row.Cell(4).GetValue<string>(),
//                    EstimationCategory = row.Cell(5).GetValue<string>(),
//                    Date = row.Cell(6).GetValue<string>(),
//                    FileId = row.Cell(7).GetValue<int>(),
//                    RowNumber = row.Cell(8).GetValue<int>(),
//                    Scope = row.Cell(9).GetValue<int>(),
//                    Scope3 = row.Cell(10).GetValue<int?>(),

//                    FuelType = row.Cell(11).GetValue<string>(),
//                    ConsumptionLabel = row.Cell(12).GetValue<string>(),
//                    Consumption = row.Cell(13).GetValue<decimal?>(),
//                    ConsumptionUnits = row.Cell(14).GetValue<string>(),
//                    Comments = row.Cell(15).GetValue<string>(),

//                    Cost = row.Cell(16).GetValue<decimal?>(),
//                    Currency = row.Cell(17).GetValue<string>(),
//                    EvidenceSourceDocument = row.Cell(18).GetValue<string>(),
//                    InstrumentType = row.Cell(19).GetValue<string>(),
//                    TagIdentifier = row.Cell(20).GetValue<string>(),

//                    BiofuelPercentage = row.Cell(21).GetValue<decimal?>(),
//                    SystemId = row.Cell(22).GetValue<string>(),
//                    MPRN = row.Cell(23).GetValue<string>(),
//                    ClimateChangeLevyCCL = row.Cell(24).GetValue<decimal?>(),
//                    CRCCost = row.Cell(25).GetValue<decimal?>(),

//                    BreakDownValue = row.Cell(26).GetValue<decimal?>(),

//                    Modelled =
//                        row.Cell(27).GetValue<bool>(),

//                    DataType =
//                        row.Cell(28).GetValue<string>()
//                });
//            }

//            return rows;
//        }

//        // Emission read
//        public static List<EmissionRecord> ReadEmission(string filePath)
//        {
//            var rows = new List<EmissionRecord>();

//            using var workbook = new XLWorkbook(filePath);

//            var ws = workbook.Worksheet("Emission");

//            foreach (var row in ws.RowsUsed().Skip(1))
//            {
//                rows.Add(new EmissionRecord
//                {
//                    NodeId = row.Cell(1).GetValue<long>(),
//                    NodeName = row.Cell(2).GetString(),
//                    NodeReference = row.Cell(3).GetString(),
//                    DataSourceName = row.Cell(4).GetString(),
//                    EstimationCategory = row.Cell(5).GetString(),
//                    Date = row.Cell(6).GetString(),
//                    FileId = row.Cell(7).GetValue<long>(),
//                    RowNumber = row.Cell(8).GetValue<long>(),
//                    Scope = row.Cell(9).GetValue<int>(),
//                    Scope3 = SafeInt(row.Cell(10)),

//                    MarketbasedEmissionsCO2e =
//                        ToJson(row.Cell(11).GetString()),

//                    MarketbasedEmissionsCO2eunits =
//                        ToJson(row.Cell(12).GetString()),

//                    FuelType = row.Cell(13).GetString(),

//                    Biofuel = ToJson(row.Cell(14).GetString()),
//                    SystemID = ToJson(row.Cell(15).GetString()),
//                    Mprn = ToJson(row.Cell(16).GetString()),
//                    ClimateChangeLevyCCL = ToJson(row.Cell(17).GetString()),
//                    CrcCost = ToJson(row.Cell(18).GetString()),
//                    TagIdentifier = ToJson(row.Cell(19).GetString()),
//                    EvidenceSourceDocument = ToJson(row.Cell(20).GetString()),
//                    InstrumentType = ToJson(row.Cell(21).GetString()),

//                    MarketbasedEmissionsFactorkgCO2units =
//                        ToJson(row.Cell(22).GetString()),

//                    EfCO2 = SafeDecimal(row.Cell(23)),
//                    TCO2 = SafeDecimal(row.Cell(24)),
//                    EfCH4 = SafeDecimal(row.Cell(25)),
//                    TCH4 = SafeDecimal(row.Cell(26)),
//                    EfN2O = SafeDecimal(row.Cell(27)),
//                    TN2O = SafeDecimal(row.Cell(28)),
//                    TCO2e = SafeDecimal(row.Cell(29)),

//                    BiofuelEFCO2 = SafeDecimal(row.Cell(30)),
//                    BiofuelTCO2e = SafeDecimal(row.Cell(31)),
//                    OutofScopeEFCO2 = SafeDecimal(row.Cell(32)),
//                    OutofScopeTCO2e = SafeDecimal(row.Cell(33)),
//                    SupplyChainEFCO2 = SafeDecimal(row.Cell(34)),
//                    SupplyChainTCO2e = SafeDecimal(row.Cell(35)),
//                    BiofuelSCEFCO2 = SafeDecimal(row.Cell(36)),
//                    BiofuelSCTCO2e = SafeDecimal(row.Cell(37)),
//                    TotalTCO2e = SafeDecimal(row.Cell(38)),

//                    EmissionsFactorSource = row.Cell(39).GetString(),

//                    MappedFERAfactors =
//                        ToJson(row.Cell(40).GetString()),

//                    Publication = row.Cell(41).GetString(),
//                    Gwp = row.Cell(42).GetString(),
//                    ConsumptionLabel = row.Cell(43).GetString(),
//                    Modelled = row.Cell(44).GetString(),
//                    DataType = row.Cell(45).GetString()
//                });
//            }

//            return rows;
//        }

//        private static decimal? SafeDecimal(IXLCell cell)
//        {
//            if (cell.IsEmpty())
//                return null;

//            if (cell.TryGetValue<decimal>(out var numericValue))
//                return numericValue;

//            var text = cell.GetString().Trim();

//            if (string.IsNullOrWhiteSpace(text))
//                return null;

//            if (decimal.TryParse(
//                text,
//                System.Globalization.NumberStyles.Float,
//                System.Globalization.CultureInfo.InvariantCulture,
//                out var value))
//            {
//                return value;
//            }

//            throw new FormatException(
//                $"Invalid decimal value '{text}' at {cell.Address}");
//        }

//        private static int? SafeInt(IXLCell cell)
//        {
//            var text = cell.GetString();

//            if (string.IsNullOrWhiteSpace(text))
//                return null;

//            if (int.TryParse(text, out var value))
//                return value;

//            return null;
//        }

//        private static JsonElement? ToJson(string? value)
//        {
//            if (string.IsNullOrWhiteSpace(value))
//                return null;

//            return JsonDocument.Parse(
//                JsonSerializer.Serialize(value))
//                .RootElement.Clone();
//        }

//        private static JsonElement? ToJsonElement(object? value)
//        {
//            if (value == null)
//                return null;

//            return JsonDocument
//                .Parse(
//                    JsonSerializer.Serialize(value))
//                .RootElement.Clone();
//        }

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
//                        row.Cell(7).GetValue<DateTime?>()
//                });
//            }

//            return rows;
//        }
//    }
//}