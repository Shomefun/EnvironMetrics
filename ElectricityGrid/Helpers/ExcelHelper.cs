//using ClosedXML.Excel;
//using Electricity_grid_extraction.Models;

//namespace Electricity_grid_extraction.Helpers
//{
//    public static class ExcelHelper
//    {
//        public static void ExportNodes(List<Node> nodes)
//        {
//            string folder =
//    @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Electricity grid";

//            Directory.CreateDirectory(folder);

//            string filePath =
//                Path.Combine(folder, "Nodes.xlsx");

//            using var workbook = new XLWorkbook();

//            var ws = workbook.Worksheets.Add("Nodes");

//            ws.Cell(1, 1).Value = "NodeId";
//            ws.Cell(1, 2).Value = "NodeName";
//            ws.Cell(1, 3).Value = "StartDate";
//            ws.Cell(1, 4).Value = "EndDate";
//            ws.Cell(1, 5).Value = "City";
//            ws.Cell(1, 6).Value = "PostCode";
//            ws.Cell(1, 7).Value = "Location";

//            int row = 2;

//            foreach (var node in nodes)
//            {
//                ws.Cell(row, 1).Value = node.NodeId;
//                ws.Cell(row, 2).Value = node.NodeName;
//                ws.Cell(row, 3).Value = node.StartDate;
//                ws.Cell(row, 4).Value = node.EndDate;
//                ws.Cell(row, 5).Value = node.City;
//                ws.Cell(row, 6).Value = node.PostCode;
//                ws.Cell(row, 7).Value = node.Location;

//                row++;
//            }

//            workbook.SaveAs(filePath);

//            Console.WriteLine($"Created: {filePath}");
//        }

//        //Datasources
//        public static void ExportDatasources(
//    List<DataSource> datasources)
//        {
//            string folder =
//    @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Electricity grid";

//            Directory.CreateDirectory(folder);

//            string filePath =
//                Path.Combine(folder,
//                             "Datasources.xlsx");

//            using var workbook =
//                new XLWorkbook();

//            var ws =
//                workbook.Worksheets.Add("Datasources");

//            ws.Cell(1, 1).Value = "DatasourceId";
//            ws.Cell(1, 2).Value = "DatasourceName";
//            ws.Cell(1, 3).Value = "NodeName";
//            ws.Cell(1, 4).Value = "Country";
//            ws.Cell(1, 5).Value = "EmissionType";
//            ws.Cell(1, 6).Value = "EmissionFactorSource";

//            int row = 2;

//            foreach (var d in datasources)
//            {
//                ws.Cell(row, 1).Value = d.DataSourceId;
//                ws.Cell(row, 2).Value = d.DataSourceName;
//                ws.Cell(row, 3).Value = d.NodeName;
//                ws.Cell(row, 4).Value = d.Country;
//                ws.Cell(row, 5).Value = d.EmissionType;
//                ws.Cell(row, 6).Value = d.EmissionFactorSource;

//                row++;
//            }

//            workbook.SaveAs(filePath);

//            Console.WriteLine(
//                $"Created {filePath}");
//        }

//        //Files
//        public static void ExportFiles(
//    List<FileRecord> files)
//        {

//            string folder =
//@"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Electricity grid";

//            Directory.CreateDirectory(folder);

//            string filePath =
//                Path.Combine(folder,
//                             "Files_sample.xlsx");

//            using var workbook =
//                new XLWorkbook();

//            var ws =
//                workbook.Worksheets.Add("Files");

//            ws.Cell(1, 1).Value = "FileId";
//            ws.Cell(1, 2).Value = "NodeId";
//            ws.Cell(1, 3).Value = "DatasourceId";
//            ws.Cell(1, 4).Value = "FileName";
//            ws.Cell(1, 5).Value = "ActivityType";
//            ws.Cell(1, 6).Value = "FromDate";
//            ws.Cell(1, 7).Value = "ToDate";
//            ws.Cell(1, 8).Value = "DateUpdated";
//            ws.Cell(1, 9).Value = "FileStatus";

//            int row = 2;

//            foreach (var file in files)
//            {
//                ws.Cell(row, 1).Value = file.FileId;
//                ws.Cell(row, 2).Value = file.NodeId;
//                ws.Cell(row, 3).Value = file.DataSourceId;
//                ws.Cell(row, 4).Value = file.FileName;
//                ws.Cell(row, 5).Value = file.ActivityType;
//                ws.Cell(row, 6).Value = file.FromDate;
//                ws.Cell(row, 7).Value = file.ToDate;
//                ws.Cell(row, 8).Value = file.DateUpdated?.ToString("yyyy-MM-dd");
//                ws.Cell(row, 9).Value = file.FileStatus;

//                row++;
//            }

//            workbook.SaveAs(filePath);

//            Console.WriteLine($"Created {filePath}");
//        }




//        // consumption
//        public static void ExportConsumption(
//     List<ConsumptionRecord> consumptionRows,
//     string filename)
//        {
//            string folder =
//    @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Electricity grid";

//            Directory.CreateDirectory(folder);

//            string filePath =
//                Path.Combine(folder, filename);

//            using var workbook = new XLWorkbook();

//            var ws = workbook.Worksheets.Add("Consumption");

//            string[] headers =
//{
//    "fileId",
//    "rowNumber",
//    "nodeReference",
//    "date",
//    "customDatasourceUnit",
//    "consumptionLabel",
//    "consumption",
//    "consumptionUnits",
//    "comments",
//    "cost",
//    "currency",
//    "DataType"
//};

//            for (int i = 0; i < headers.Length; i++)
//            {
//                ws.Cell(1, i + 1).Value = headers[i];
//            }

//            int row = 2;

//            foreach (var item in consumptionRows)
//            {
//                int col = 1;

//                ws.Cell(row, col++).Value = item.fileId;
//                ws.Cell(row, col++).Value = item.rowNumber;
//                ws.Cell(row, col++).Value = item.nodeReference;
//                ws.Cell(row, col++).Value = item.date;
//                ws.Cell(row, col++).Value = item.customDatasourceUnit;
//                ws.Cell(row, col++).Value = item.consumptionLabel;
//                ws.Cell(row, col++).Value = item.consumption;
//                ws.Cell(row, col++).Value = item.consumptionUnits;
//                ws.Cell(row, col++).Value = item.comments;
//                ws.Cell(row, col++).Value = item.cost;
//                ws.Cell(row, col++).Value = item.currency;
//                ws.Cell(row, col++).Value = item.DataType;

//                row++;
//            }

//            ws.Columns().AdjustToContents();

//            workbook.SaveAs(filePath);

//            Console.WriteLine($"Created: {filePath}");
//        }

//        //Emission
//        public static void ExportEmission(
//     List<EmissionRecord> emissionRows,
//     string filename)
//        {
//            string folder =
//                @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Electricity grid";

//            Directory.CreateDirectory(folder);

//            string filePath = Path.Combine(folder, filename);

//            using var workbook = new XLWorkbook();
//            var ws = workbook.Worksheets.Add("Emission");

//            string[] headers =
//            {
//        "nodeId",
//        "nodeName",
//        "nodeReference",
//        "dataSourceName",
//        "estimationCategory",
//        "date",
//        "fileId",
//        "rowNumber",
//        "scope",
//        "scope3",
//        "marketbasedEmissionsCO2e",
//        "marketbasedEmissionsCO2eunits",
//        "gridElectricityType",
//        "dataQuality",
//        "mpans",
//        "climateChangeLevyCCL",
//        "crcCost",
//        "cost",
//        "currency",
//        "tagIdentifier",
//        "evidenceSourceDocument",
//        "instrumentType",
//        "marketbasedEmissionsFactorkgCO2units",
//        "efCO2",
//        "tCO2",
//        "efCH4",
//        "tCH4",
//        "efN2O",
//        "tN2O",
//        "tCO2e",
//        "supplyChainEFCO2",
//        "sctCO2",
//        "transmissionEFCO2",
//        "transtCO2",
//        "transmissionEFCH4",
//        "transtCH4",
//        "transmissionEFN2O",
//        "transtN2O",
//        "transmissionSCEFCO2",
//        "transSCtCO2",
//        "totaltCO2e",
//        "emissionsFactorSource",
//        "mappedFERAfactors",
//        "publication",
//        "gwp",
//        "totalMarketbasedtCO2e",
//        "residualMixEmissionsFactorSource",
//        "residualMixEF",
//        "residualMixtCO2e",
//        "comments",
//        "consumptionLabel"
//    };

//            for (int i = 0; i < headers.Length; i++)
//                ws.Cell(1, i + 1).Value = headers[i];

//            var propertyNames = new Dictionary<string, string>(
//                StringComparer.OrdinalIgnoreCase)
//            {
//                ["totaltCO2e"] = "totalTCO2e",
//                ["mappedFERAfactors"] = "mappedFRAFactors",
//                ["residualMixtCO2e"] = "residualMixTCO2e"
//            };

//            var properties = typeof(EmissionRecord)
//                .GetProperties()
//                .ToDictionary(
//                    p => p.Name,
//                    p => p,
//                    StringComparer.OrdinalIgnoreCase);

//            int row = 2;

//            foreach (var item in emissionRows)
//            {
//                for (int i = 0; i < headers.Length; i++)
//                {
//                    string column = headers[i];

//                    string propertyName =
//                        propertyNames.TryGetValue(column, out var mapped)
//                            ? mapped
//                            : column;

//                    if (!properties.TryGetValue(propertyName, out var property))
//                        throw new Exception(
//                            $"Missing EmissionRecord property: {propertyName}");

//                    object? value = property.GetValue(item);
//                    var cell = ws.Cell(row, i + 1);

//                    if (value == null)
//                        continue;

//                    switch (value)
//                    {
//                        case DateTime date:
//                            cell.Value = date;
//                            cell.Style.DateFormat.Format = "yyyy-MM-dd";
//                            break;

//                        case decimal number:
//                            cell.Value = number;
//                            break;

//                        case int number:
//                            cell.Value = number;
//                            break;

//                        case long number:
//                            cell.Value = number;
//                            break;

//                        default:
//                            cell.Value = value.ToString() ?? "";
//                            break;
//                    }
//                }

//                row++;
//            }

//            ws.Columns().AdjustToContents();

//            workbook.SaveAs(filePath);

//            Console.WriteLine($"Created: {filePath}");
//        }
//        // Input Export - Batch Wise
//        public static void ExportInput(
//            List<InputRecord> rows,
//            string fileName)
//        {
//            string folder =
//                @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Electricity grid";

//            Directory.CreateDirectory(folder);

//            string filePath = Path.Combine(folder, fileName);

//            using var workbook = new XLWorkbook();

//            var ws = workbook.Worksheets.Add("Input");

//            ws.Cell(1, 1).Value = "FileId";
//            ws.Cell(1, 2).Value = "RowNumber";
//            ws.Cell(1, 3).Value = "FieldName";
//            ws.Cell(1, 4).Value = "StringValue";
//            ws.Cell(1, 5).Value = "DecimalValue";
//            ws.Cell(1, 6).Value = "IntegerValue";
//            ws.Cell(1, 7).Value = "DateValue";

//            int row = 2;

//            foreach (var item in rows)
//            {
//                ws.Cell(row, 1).Value = item.FileId;
//                ws.Cell(row, 2).Value = item.RowNumber;
//                ws.Cell(row, 3).Value = item.FieldName;
//                ws.Cell(row, 4).Value = item.StringValue;
//                ws.Cell(row, 5).Value = item.DecimalValue;
//                ws.Cell(row, 6).Value = item.IntegerValue;
//                ws.Cell(row, 7).Value = item.DateValue;

//                row++;
//            }

//            ws.Columns().AdjustToContents();

//            workbook.SaveAs(filePath);

//            Console.WriteLine($"Created: {filePath}");
//        }

//    }
//}