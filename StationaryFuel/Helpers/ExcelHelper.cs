//using ClosedXML.Excel;
//using Stationary_Fuel_extraction.Models;



//namespace Stationary_Fuel_extraction.Helpers
//{
//    public static class ExcelHelper
//    {
//        public static void ExportNodes(List<Node> nodes)
//        {
//            string folder =
//    @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Stationary fuel";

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
//                @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Stationary Fuel";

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
          
//                string folder =
//    @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Stationary fuel"; 

//            Directory.CreateDirectory(folder);

//            string filePath =
//                Path.Combine(folder,
//                             "Files.xlsx");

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
//    List<ConsumptionRecord> consumptionRows, string filename)
        
//        {
//            string folder =
//                @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Stationary fuel";

//            Directory.CreateDirectory(folder);

//            string filePath =
//                Path.Combine(folder, filename);

//            using var workbook = new XLWorkbook();

//            var ws =
//                workbook.Worksheets.Add("Consumption");

//            // Headers

//            ws.Cell(1, 1).Value = "NodeId";
//            ws.Cell(1, 2).Value = "NodeName";
//            ws.Cell(1, 3).Value = "NodeReference";
//            ws.Cell(1, 4).Value = "DataSourceName";
//            ws.Cell(1, 5).Value = "EstimationCategory";
//            ws.Cell(1, 6).Value = "Date";
//            ws.Cell(1, 7).Value = "FileId";
//            ws.Cell(1, 8).Value = "RowNumber";
//            ws.Cell(1, 9).Value = "Scope";
//            ws.Cell(1, 10).Value = "Scope3";

//            ws.Cell(1, 11).Value = "FuelType";
//            ws.Cell(1, 12).Value = "ConsumptionLabel";
//            ws.Cell(1, 13).Value = "Consumption";
//            ws.Cell(1, 14).Value = "ConsumptionUnits";
//            ws.Cell(1, 15).Value = "Comments";

//            ws.Cell(1, 16).Value = "Cost";
//            ws.Cell(1, 17).Value = "Currency";

//            ws.Cell(1, 18).Value = "EvidenceSourceDocument";
//            ws.Cell(1, 19).Value = "InstrumentType";
//            ws.Cell(1, 20).Value = "TagIdentifier";

//            ws.Cell(1, 21).Value = "BiofuelPercentage";
//            ws.Cell(1, 22).Value = "SystemId";
//            ws.Cell(1, 23).Value = "MPRN";

//            ws.Cell(1, 24).Value = "ClimateChangeLevyCCL";
//            ws.Cell(1, 25).Value = "CRCCost";

//            ws.Cell(1, 26).Value = "BreakDownValue";
//            ws.Cell(1, 27).Value = "Modelled";
//            ws.Cell(1, 28).Value = "DataType";

//            int row = 2;

//            foreach (var item in consumptionRows)
//            {
//                ws.Cell(row, 1).Value = item.NodeId;
//                ws.Cell(row, 2).Value = item.NodeName;
//                ws.Cell(row, 3).Value = item.NodeReference;
//                ws.Cell(row, 4).Value = item.DataSourceName;
//                ws.Cell(row, 5).Value = item.EstimationCategory;
//                ws.Cell(row, 6).Value = item.Date;
//                ws.Cell(row, 7).Value = item.FileId;
//                ws.Cell(row, 8).Value = item.RowNumber;
//                ws.Cell(row, 9).Value = item.Scope;
//                ws.Cell(row, 10).Value = item.Scope3;

//                ws.Cell(row, 11).Value = item.FuelType;
//                ws.Cell(row, 12).Value = item.ConsumptionLabel;
//                ws.Cell(row, 13).Value = item.Consumption;
//                ws.Cell(row, 14).Value = item.ConsumptionUnits;
//                ws.Cell(row, 15).Value = item.Comments;

//                ws.Cell(row, 16).Value = item.Cost;
//                ws.Cell(row, 17).Value = item.Currency;

//                ws.Cell(row, 18).Value = item.EvidenceSourceDocument;
//                ws.Cell(row, 19).Value = item.InstrumentType;
//                ws.Cell(row, 20).Value = item.TagIdentifier;

//                ws.Cell(row, 21).Value = item.BiofuelPercentage;
//                ws.Cell(row, 22).Value = item.SystemId;
//                ws.Cell(row, 23).Value = item.MPRN;

//                ws.Cell(row, 24).Value = item.ClimateChangeLevyCCL;
//                ws.Cell(row, 25).Value = item.CRCCost;

//                ws.Cell(row, 26).Value = item.BreakDownValue;
//                ws.Cell(row, 27).Value = item.Modelled;
//                ws.Cell(row, 28).Value = item.DataType;

//                row++;
//            }

//            ws.Columns().AdjustToContents();

//            workbook.SaveAs(filePath);

//            Console.WriteLine(
//                $"Created: {filePath}");
//        }

//        //Emission
//        public static void ExportEmission(List<EmissionRecord> emissionRows, string filename)
//        {
//            string folder =
//                @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Stationary fuel";

//            Directory.CreateDirectory(folder);

//            string filePath = Path.Combine(folder, filename);

//            using var workbook = new XLWorkbook();

//            var ws = workbook.Worksheets.Add("Emission");

//            string[] headers =
//            {
//        "NodeId",
//        "NodeName",
//        "NodeReference",
//        "DataSourceName",
//        "EstimationCategory",
//        "Date",
//        "FileId",
//        "RowNumber",
//        "Scope",
//        "Scope3",
//        "MarketbasedEmissionsCO2e",
//        "MarketbasedEmissionsCO2eunits",
//        "FuelType",
//        "Biofuel",
//        "SystemID",
//        "Mprn",
//        "ClimateChangeLevyCCL",
//        "CrcCost",
//        "TagIdentifier",
//        "EvidenceSourceDocument",
//        "InstrumentType",
//        "MarketbasedEmissionsFactorkgCO2units",
//        "EfCO2",
//        "TCO2",
//        "EfCH4",
//        "TCH4",
//        "EfN2O",
//        "TN2O",
//        "TCO2e",
//        "BiofuelEFCO2",
//        "BiofuelTCO2e",
//        "OutofScopeEFCO2",
//        "OutofScopeTCO2e",
//        "SupplyChainEFCO2",
//        "SupplyChainTCO2e",
//        "BiofuelSCEFCO2",
//        "BiofuelSCTCO2e",
//        "TotalTCO2e",
//        "EmissionsFactorSource",
//        "MappedFERAfactors",
//        "Publication",
//        "Gwp",
//        "ConsumptionLabel",
//        "Modelled",
//        "DataType"
//    };

//            for (int i = 0; i < headers.Length; i++)
//            {
//                ws.Cell(1, i + 1).Value = headers[i];
//            }

//            int row = 2;

//            foreach (var item in emissionRows)
//            {
//                int col = 1;

//                ws.Cell(row, col++).Value = item.NodeId;
//                ws.Cell(row, col++).Value = item.NodeName;
//                ws.Cell(row, col++).Value = item.NodeReference;
//                ws.Cell(row, col++).Value = item.DataSourceName;
//                ws.Cell(row, col++).Value = item.EstimationCategory;
//                ws.Cell(row, col++).Value = item.Date;
//                ws.Cell(row, col++).Value = item.FileId;
//                ws.Cell(row, col++).Value = item.RowNumber;
//                ws.Cell(row, col++).Value = item.Scope;
//                ws.Cell(row, col++).Value = item.Scope3;

//                WriteJsonValue(ws.Cell(row, col++), item.MarketbasedEmissionsCO2e);
//                WriteJsonValue(ws.Cell(row, col++), item.MarketbasedEmissionsCO2eunits);

//                ws.Cell(row, col++).Value = item.FuelType;

//                WriteJsonValue(ws.Cell(row, col++), item.Biofuel);
//                WriteJsonValue(ws.Cell(row, col++), item.SystemID);
//                WriteJsonValue(ws.Cell(row, col++), item.Mprn);
//                WriteJsonValue(ws.Cell(row, col++), item.ClimateChangeLevyCCL);
//                WriteJsonValue(ws.Cell(row, col++), item.CrcCost);
//                WriteJsonValue(ws.Cell(row, col++), item.TagIdentifier);
//                WriteJsonValue(ws.Cell(row, col++), item.EvidenceSourceDocument);
//                WriteJsonValue(ws.Cell(row, col++), item.InstrumentType);
//                WriteJsonValue(
//                    ws.Cell(row, col++),
//                    item.MarketbasedEmissionsFactorkgCO2units);

//                ws.Cell(row, col++).Value = item.EfCO2;
//                ws.Cell(row, col++).Value = item.TCO2;
//                ws.Cell(row, col++).Value = item.EfCH4;
//                ws.Cell(row, col++).Value = item.TCH4;
//                ws.Cell(row, col++).Value = item.EfN2O;
//                ws.Cell(row, col++).Value = item.TN2O;
//                ws.Cell(row, col++).Value = item.TCO2e;

//                ws.Cell(row, col++).Value = item.BiofuelEFCO2;
//                ws.Cell(row, col++).Value = item.BiofuelTCO2e;
//                ws.Cell(row, col++).Value = item.OutofScopeEFCO2;
//                ws.Cell(row, col++).Value = item.OutofScopeTCO2e;
//                ws.Cell(row, col++).Value = item.SupplyChainEFCO2;
//                ws.Cell(row, col++).Value = item.SupplyChainTCO2e;
//                ws.Cell(row, col++).Value = item.BiofuelSCEFCO2;
//                ws.Cell(row, col++).Value = item.BiofuelSCTCO2e;
//                ws.Cell(row, col++).Value = item.TotalTCO2e;

//                ws.Cell(row, col++).Value = item.EmissionsFactorSource;
//                WriteJsonValue(ws.Cell(row, col++), item.MappedFERAfactors);
//                ws.Cell(row, col++).Value = item.Publication;
//                ws.Cell(row, col++).Value = item.Gwp;
//                ws.Cell(row, col++).Value = item.ConsumptionLabel;

//                col++; // Modelled: left blank, as in the original export.

//                ws.Cell(row, col++).Value = item.DataType;

//                row++;
//            }

//            ws.Columns().AdjustToContents();

//            workbook.SaveAs(filePath);

//            Console.WriteLine($"Created: {filePath}");
//        }

//        private static void WriteJsonValue(
//            ClosedXML.Excel.IXLCell cell,
//            System.Text.Json.JsonElement? value)
//        {
//            if (!value.HasValue)
//                return;

//            var element = value.Value;

//            switch (element.ValueKind)
//            {
//                case System.Text.Json.JsonValueKind.Null:
//                case System.Text.Json.JsonValueKind.Undefined:
//                    break;

//                case System.Text.Json.JsonValueKind.String:
//                    cell.Value = element.GetString();
//                    break;

//                case System.Text.Json.JsonValueKind.Number:
//                    if (element.TryGetDouble(out double number))
//                        cell.Value = number;
//                    else
//                        cell.Value = element.GetRawText();
//                    break;

//                case System.Text.Json.JsonValueKind.True:
//                    cell.Value = true;
//                    break;

//                case System.Text.Json.JsonValueKind.False:
//                    cell.Value = false;
//                    break;

//                default:
//                    // Store objects and arrays as JSON text.
//                    cell.Value = element.GetRawText();
//                    break;
//            }
//        }



//    }
//}