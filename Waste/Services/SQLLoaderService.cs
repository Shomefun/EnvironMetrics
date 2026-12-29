using Dapper;
using Waste_Extraction.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Text.Json;
using Serilog;

namespace Waste_Extraction.Services
{
    public class SQLLoaderService
    {
        private readonly string _connectionString;

        public SQLLoaderService(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task TruncateWasteTablesAsync()
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.EnvironmentInput_Waste;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Consumption_Waste;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Emission_Waste;",
                    transaction: transaction);

                transaction.Commit();

                Log.Information("All Waste tables truncated successfully.");
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
       
        // Get Fileid
        public async Task<List<FileRecord>> GetFileid()
        {
            using var con = GetConnection();

            const string sql = @"
        SELECT
            FileId,
            NodeId,
            DatasourceId AS DataSourceId,
            ActivityType,
            FileStatus,
            FileName,
            FromDate,
            ToDate,
            DateUpdated
        FROM dbo.Master_EnvironmentFiles
        WHERE FileStatus IN ('Frozen', 'CalculationSuccessful')
          AND FileId IS NOT NULL
          AND NodeId IS NOT NULL
        ORDER BY FileId, NodeId;";

            await con.OpenAsync();

            var files = await con.QueryAsync<FileRecord>(sql);

            return files.ToList();
        }


        

        //Input Loader
        public async Task InsertWasteInputs(
      List<InputRecord> rows,
      int fileId)
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                string insertSql = @"
INSERT INTO dbo.EnvironmentInput_Waste
(
    FileId,
    RowNumber,
    FieldName,
    StringValue,
    DecimalValue,
    IntegerValue,
    DateValue
)
VALUES
(
    @FileId,
    @RowNumber,
    @FieldName,
    @StringValue,
    @DecimalValue,
    @IntegerValue,
    @DateValue
);";

                if (rows.Count > 0)
                {
                    await con.ExecuteAsync(
                        insertSql,
                        rows.Select(row => new
                        {
                            FileId = fileId,
                            row.RowNumber,
                            row.FieldName,
                            row.StringValue,
                            row.DecimalValue,
                            row.IntegerValue,
                            row.DateValue
                        }),
                        transaction,
                        commandTimeout: 300);
                }

                transaction.Commit();

                Log.Information(
                    $"Waste FileId {fileId}: {rows.Count} rows inserted.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Information(
                    $"Waste Input insertion failed for FileId {fileId}: {ex.Message}");

                throw;
            }
        }

        // Emission load
        public async Task InsertWasteEmissions(
            List<EmissionRecord> rows)
        {
            using var con = GetConnection();

            Log.Information($"Rows to load: {rows.Count}");

            string sql = @"
    INSERT INTO dbo.Emission_Waste
    (
        fileId,
        rowNumber,
        nodeId,
        date,
        marketbasedEmissionsFactorkgCO2units,
        marketbasedEmissionsCO2e,
        marketbasedEmissionsCO2eunits,
        efCO2,
        tCO2,
        efCH4,
        tCH4,
        defraRecycledEFCO2,
        defraVirginEFCO2,
        defraRecycledtCO2e,
        bcAvoidedEFCO2,
        bcAvoidedtCO2e,
        bcRecyclingTreatmentEFCO2,
        bcIncinerationTreatmentEFCO2,
        bcTreatmenttCO2e,
        bcVirginEFCO2,
        bcRecyclingEFCO2,
        bcRecyclingtCO2e,
        defraMaterialConsumptionEFCO2,
        defraMaterialConsumptiontCO2e,
        totaltCO2e,
        emissionsFactorSource,
        publication,
        siteNameCommercial
    )
    VALUES
    (
        @fileId,
        @rowNumber,
        @nodeId,
        @date,
        @marketbasedEmissionsFactorkgCO2units,
        @marketbasedEmissionsCO2e,
        @marketbasedEmissionsCO2eunits,
        @efCO2,
        @tCO2,
        @efCH4,
        @tCH4,
        @defraRecycledEFCO2,
        @defraVirginEFCO2,
        @defraRecycledtCO2e,
        @bcAvoidedEFCO2,
        @bcAvoidedtCO2e,
        @bcRecyclingTreatmentEFCO2,
        @bcIncinerationTreatmentEFCO2,
        @bcTreatmenttCO2e,
        @bcVirginEFCO2,
        @bcRecyclingEFCO2,
        @bcRecyclingtCO2e,
        @defraMaterialConsumptionEFCO2,
        @defraMaterialConsumptiontCO2e,
        @totaltCO2e,
        @emissionsFactorSource,
        @publication,
        @siteNameCommercial
    );";

            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                int inserted = await con.ExecuteAsync(
                    sql,
                    rows,
                    transaction: transaction,
                    commandTimeout: 300);

                transaction.Commit();

                Log.Information(
                    $"Waste Emission records inserted: {inserted}");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Information(
                    $"Waste Emission insertion failed: {ex.Message}");

                throw;
            }
        }

        // Consumption Load
        public async Task InsertWasteConsumption(List<ConsumptionRecord> rows)
        {
            using var con = GetConnection();

            Log.Information($"Waste Consumption rows to load: {rows.Count}");

            if (rows.Count == 0)
            {
                Log.Information("No Waste Consumption records to insert.");
                return;
            }

            string sql = @"
INSERT INTO dbo.Consumption_Waste
(
    nodeId,
    nodeName,
    nodeReference,
    dataSourceName,
    estimationCategory,
    [date],
    fileId,
    rowNumber,
    scope,
    scope3,
    materialType,
    treatmentType,
    treatmentTypeOfPurchasedMaterials,
    consumption,
    consumptionUnits,
    recycledContentOfPurchasedMaterials,
    landfillTax,
    cost,
    currency,
    tagIdentifier,
    evidenceSourceDocument,
    instrumentType,
    comments,
    wasteCategory,
    fate,
    consumptionLabel
)
VALUES
(
    @nodeId,
    @nodeName,
    @nodeReference,
    @dataSourceName,
    @estimationCategory,
    @date,
    @fileId,
    @rowNumber,
    @scope,
    @scope3,
    @materialType,
    @treatmentType,
    @treatmentTypeOfPurchasedMaterials,
    @consumption,
    @consumptionUnits,
    @recycledContentOfPurchasedMaterials,
    @landfillTax,
    @cost,
    @currency,
    @tagIdentifier,
    @evidenceSourceDocument,
    @instrumentType,
    @comments,
    @wasteCategory,
    @fate,
    @consumptionLabel
);";

            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                int inserted = await con.ExecuteAsync(
                    sql,
                    rows,
                    transaction: transaction,
                    commandTimeout: 300);

                transaction.Commit();

                Log.Information(
                    $"Waste Consumption records inserted: {inserted}");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Information(
                    $"Waste Consumption insertion failed: {ex.Message}");

                throw;
            }
        }

    }


}
