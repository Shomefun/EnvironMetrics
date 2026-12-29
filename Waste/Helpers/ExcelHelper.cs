using ClosedXML.Excel;
using Waste_Extraction.Models;




namespace Waste_Extraction.Helpers
{
    public static class ExcelHelper
    {
        public static void ExportNodes(List<Node> nodes)
        {
            string folder =
               @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Waste_files";

            Directory.CreateDirectory(folder);

            string filePath =
                Path.Combine(folder, "Nodes.xlsx");

            using var workbook = new XLWorkbook();

            var ws = workbook.Worksheets.Add("Nodes");

            ws.Cell(1, 1).Value = "NodeId";
            ws.Cell(1, 2).Value = "NodeName";
            ws.Cell(1, 3).Value = "StartDate";
            ws.Cell(1, 4).Value = "EndDate";
            ws.Cell(1, 5).Value = "City";
            ws.Cell(1, 6).Value = "PostCode";
            ws.Cell(1, 7).Value = "Location";

            int row = 2;

            foreach (var node in nodes)
            {
                ws.Cell(row, 1).Value = node.NodeId;
                ws.Cell(row, 2).Value = node.NodeName;
                ws.Cell(row, 3).Value = node.StartDate;
                ws.Cell(row, 4).Value = node.EndDate;
                ws.Cell(row, 5).Value = node.City;
                ws.Cell(row, 6).Value = node.PostCode;
                ws.Cell(row, 7).Value = node.Location;

                row++;
            }

            workbook.SaveAs(filePath);

            Console.WriteLine($"Created: {filePath}");
        }

        //Datasources
        public static void ExportDatasources(
    List<DataSource> datasources)
        {
            string folder =
               @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Waste_files";

            Directory.CreateDirectory(folder);

            string filePath =
                Path.Combine(folder,
                             "Datasources.xlsx");

            using var workbook =
                new XLWorkbook();

            var ws =
                workbook.Worksheets.Add("Datasources");

            ws.Cell(1, 1).Value = "DatasourceId";
            ws.Cell(1, 2).Value = "DatasourceName";
            ws.Cell(1, 3).Value = "NodeName";
            ws.Cell(1, 4).Value = "Country";
            ws.Cell(1, 5).Value = "EmissionType";
            ws.Cell(1, 6).Value = "EmissionFactorSource";

            int row = 2;

            foreach (var d in datasources)
            {
                ws.Cell(row, 1).Value = d.DataSourceId;
                ws.Cell(row, 2).Value = d.DataSourceName;
                ws.Cell(row, 3).Value = d.NodeName;
                ws.Cell(row, 4).Value = d.Country;
                ws.Cell(row, 5).Value = d.EmissionType;
                ws.Cell(row, 6).Value = d.EmissionFactorSource;

                row++;
            }

            workbook.SaveAs(filePath);

            Console.WriteLine(
                $"Created {filePath}");
        }

        //Files
        public static void ExportFiles(
    List<FileRecord> files)
        {

            string folder =
           @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Waste_files";

            Directory.CreateDirectory(folder);

            string filePath =
                Path.Combine(folder,
                             "Files_sample.xlsx");

            using var workbook =
                new XLWorkbook();

            var ws =
                workbook.Worksheets.Add("Files");

            ws.Cell(1, 1).Value = "FileId";
            ws.Cell(1, 2).Value = "NodeId";
            ws.Cell(1, 3).Value = "DatasourceId";
            ws.Cell(1, 4).Value = "FileName";
            ws.Cell(1, 5).Value = "ActivityType";
            ws.Cell(1, 6).Value = "FromDate";
            ws.Cell(1, 7).Value = "ToDate";
            ws.Cell(1, 8).Value = "DateUpdated";
            ws.Cell(1, 9).Value = "FileStatus";

            int row = 2;

            foreach (var file in files)
            {
                ws.Cell(row, 1).Value = file.FileId;
                ws.Cell(row, 2).Value = file.NodeId;
                ws.Cell(row, 3).Value = file.DataSourceId;
                ws.Cell(row, 4).Value = file.FileName;
                ws.Cell(row, 5).Value = file.ActivityType;
                ws.Cell(row, 6).Value = file.FromDate;
                ws.Cell(row, 7).Value = file.ToDate;
                ws.Cell(row, 8).Value = file.DateUpdated?.ToString("yyyy-MM-dd");
                ws.Cell(row, 9).Value = file.FileStatus;

                row++;
            }

            workbook.SaveAs(filePath);

            Console.WriteLine($"Created {filePath}");
        }




        // consumption
        public static void ExportConsumption(
     List<ConsumptionRecord> consumptionRows,
     string filename)
        {
            string folder =
               @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Waste_files";

            Directory.CreateDirectory(folder);

            string filePath =
                Path.Combine(folder, filename);

            using var workbook = new XLWorkbook();

            var ws = workbook.Worksheets.Add("Consumption");

            string[] headers =
{
    "fileId",
    "rowNumber",
    "nodeReference",
    "date",
     "estimationCategory",
    "customDatasourceUnit",
    "consumptionLabel",
    "consumption",
    "consumptionUnits",
    "comments",
    "cost",
    "currency",
    "DataType"
};

            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(1, i + 1).Value = headers[i];
            }

            int row = 2;

            foreach (var item in consumptionRows)
            {
                int col = 1;

                ws.Cell(row, col++).Value = item.fileId;
                ws.Cell(row, col++).Value = item.rowNumber;
                ws.Cell(row, col++).Value = item.nodeReference;
                ws.Cell(row, col++).Value = item.date;
                ws.Cell(row, col++).Value = item.estimationCategory;
                ws.Cell(row, col++).Value = item.customDatasourceUnit;
                ws.Cell(row, col++).Value = item.consumptionLabel;
                ws.Cell(row, col++).Value = item.consumption;
                ws.Cell(row, col++).Value = item.consumptionUnits;
                ws.Cell(row, col++).Value = item.comments;
                ws.Cell(row, col++).Value = item.cost;
                ws.Cell(row, col++).Value = item.currency;
                ws.Cell(row, col++).Value = item.DataType;

                row++;
            }

            ws.Columns().AdjustToContents();

            workbook.SaveAs(filePath);

            Console.WriteLine($"Created: {filePath}");
        }

        public static void ExportEmission(
     List<EmissionRecord> emissionRows,
     string filename)
        {
            string folder =
                @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Waste_files";

            Directory.CreateDirectory(folder);

            string filePath = Path.Combine(folder, filename);

         
            // Excel allows 1,048,576 rows, including the header.
            if (emissionRows.Count > 1_048_575)
            {
                throw new InvalidOperationException(
                    "The data exceeds the Excel worksheet row limit.");
            }

            using var workbook = new XLWorkbook();

            var ws = workbook.Worksheets.Add("Waste Emission");

            string[] headers =
            {
                "fileId",
              "rowNumber",
               "nodeId",
                "date",
        "marketbasedEmissionsCO2e",
        "marketbasedEmissionsCO2eunits",
        "efCO2",
        "tCO2",
        "efCH4",
        "tCH4",
        "defraRecycledEFCO2",
        "defraVirginEFCO2",
        "defraRecycledtCO2e",
        "bcAvoidedEFCO2",
        "bcAvoidedtCO2e",
        "bcRecyclingTreatmentEFCO2",
        "bcIncinerationTreatmentEFCO2",
        "bcTreatmenttCO2e",
        "bcVirginEFCO2",
        "bcRecyclingEFCO2",
        "bcRecyclingtCO2e",
        "defraMaterialConsumptionEFCO2",
        "defraMaterialConsumptiontCO2e",
        "totaltCO2e",
        "emissionsFactorSource",
        "publication",
        "siteNameCommercial"
    };

            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(1, i + 1).Value = headers[i];
            }

            int row = 2;

            foreach (var item in emissionRows)
            {
                int col = 1;

                ws.Cell(row, col++).Value = item.fileId;
                ws.Cell(row, col++).Value = item.rowNumber;
                ws.Cell(row, col++).Value = item.nodeId;
                ws.Cell(row, col++).Value = item.date;
                ws.Cell(row, col++).Value = item.marketbasedEmissionsCO2e;
                ws.Cell(row, col++).Value = item.marketbasedEmissionsCO2eunits;
                ws.Cell(row, col++).Value = item.efCO2;
                ws.Cell(row, col++).Value = item.tCO2;
                ws.Cell(row, col++).Value = item.efCH4;
                ws.Cell(row, col++).Value = item.tCH4;
                ws.Cell(row, col++).Value = item.defraRecycledEFCO2;
                ws.Cell(row, col++).Value = item.defraVirginEFCO2;
                ws.Cell(row, col++).Value = item.defraRecycledtCO2e;
                ws.Cell(row, col++).Value = item.bcAvoidedEFCO2;
                ws.Cell(row, col++).Value = item.bcAvoidedtCO2e;
                ws.Cell(row, col++).Value = item.bcRecyclingTreatmentEFCO2;
                ws.Cell(row, col++).Value = item.bcIncinerationTreatmentEFCO2;
                ws.Cell(row, col++).Value = item.bcTreatmenttCO2e;
                ws.Cell(row, col++).Value = item.bcVirginEFCO2;
                ws.Cell(row, col++).Value = item.bcRecyclingEFCO2;
                ws.Cell(row, col++).Value = item.bcRecyclingtCO2e;
                ws.Cell(row, col++).Value = item.defraMaterialConsumptionEFCO2;
                ws.Cell(row, col++).Value = item.defraMaterialConsumptiontCO2e;
                ws.Cell(row, col++).Value = item.totaltCO2e;
                ws.Cell(row, col++).Value = item.emissionsFactorSource;
                ws.Cell(row, col++).Value = item.publication;
                ws.Cell(row, col++).Value = item.siteNameCommercial;

                row++;
            }

            ws.Columns().AdjustToContents();

            workbook.SaveAs(filePath);

            Console.WriteLine($"Created: {filePath}");
        }
        //Input 
        // Waste Input Export - Batch Wise
        public static void ExportInput(
            List<InputRecord> inputRows,
            string fileName)
        {
            string folder =
                @"C:\Users\KIZHAPX\OneDrive - Abbott\Documents\Envirometrics\Waste_files";

            Directory.CreateDirectory(folder);

            string filePath = Path.Combine(folder, fileName);

            using var workbook = new XLWorkbook();

            var ws = workbook.Worksheets.Add("Input");

            // Headers
            ws.Cell(1, 1).Value = "FileId";
            ws.Cell(1, 2).Value = "RowNumber";
            ws.Cell(1, 3).Value = "FieldName";
            ws.Cell(1, 4).Value = "StringValue";
            ws.Cell(1, 5).Value = "DecimalValue";
            ws.Cell(1, 6).Value = "IntegerValue";
            ws.Cell(1, 7).Value = "DateValue";

            int row = 2;

            foreach (var item in inputRows)
            {
                ws.Cell(row, 1).Value = item.FileId;
                ws.Cell(row, 2).Value = item.RowNumber;
                ws.Cell(row, 3).Value = item.FieldName;
                ws.Cell(row, 4).Value = item.StringValue;
                ws.Cell(row, 5).Value = item.DecimalValue;
                ws.Cell(row, 6).Value = item.IntegerValue;
                ws.Cell(row, 7).Value = item.DateValue;

                row++;
            }

            ws.Columns().AdjustToContents();

            workbook.SaveAs(filePath);

            Console.WriteLine(
                $"Created: {filePath} | Rows: {inputRows.Count}");
        }

        private static void WriteJsonValue(
            ClosedXML.Excel.IXLCell cell,
            System.Text.Json.JsonElement? value)
        {
            if (!value.HasValue)
                return;

            var element = value.Value;

            switch (element.ValueKind)
            {
                case System.Text.Json.JsonValueKind.Null:
                case System.Text.Json.JsonValueKind.Undefined:
                    break;

                case System.Text.Json.JsonValueKind.String:
                    cell.Value = element.GetString();
                    break;

                case System.Text.Json.JsonValueKind.Number:
                    if (element.TryGetDouble(out double number))
                        cell.Value = number;
                    else
                        cell.Value = element.GetRawText();
                    break;

                case System.Text.Json.JsonValueKind.True:
                    cell.Value = true;
                    break;

                case System.Text.Json.JsonValueKind.False:
                    cell.Value = false;
                    break;

                default:
                    // Store objects and arrays as JSON text.
                    cell.Value = element.GetRawText();
                    break;
            }
        }



    }
}