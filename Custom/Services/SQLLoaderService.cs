using Dapper;
using Custom_extraction.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Text.Json;
using Serilog;

namespace Custom_extraction.Services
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

        public async Task TruncateCustomTables()
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.EnvironmentInput_Custom;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Consumption_Custom;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Emission_Custom;",
                    transaction: transaction);

                transaction.Commit();

                Log.Information("All Custom tables truncated successfully.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(ex,
                    "Custom table truncation failed.");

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


        //Consumption

        public async Task InsertCustomConsumption(
    List<ConsumptionRecord> rows)
        {
            using var con = GetConnection();

            Console.WriteLine($"Rows to load: {rows.Count}");

            if (rows.Count == 0)
            {
                Log.Information("No Custom Consumption records to insert.");
                return;
            }

            string sql = @"
INSERT INTO dbo.Consumption_Custom
(
    fileId,
    rowNumber,
    nodeReference,
    [Date],
    Estimation_Category,
    customDatasourceUnit,
    consumptionLabel,
    consumption,
    consumptionUnits,
    comments,
    cost,
    currency,
    DataType,
    CreatedDate
)
VALUES
(
    @fileId,
    @rowNumber,
    @nodeReference,
    @date,
    @estimationCategory,
    @customDatasourceUnit,
    @consumptionLabel,
    @consumption,
    @consumptionUnits,
    @comments,
    @cost,
    @currency,
    @DataType,
    GETDATE()
)";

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
                    "Custom Consumption records inserted: {Inserted}",
                    inserted);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(
                    ex,
                    "Custom Consumption insertion failed. Rows attempted: {Count}",
                    rows.Count);

                throw;
            }
        }

        public async Task InsertCustomEmissions(
    List<EmissionRecord> rows)
        {
            using var con = GetConnection();

            Console.WriteLine($"Rows to load: {rows.Count}");

            if (rows.Count == 0)
            {
                Log.Information("No Custom Emission records to insert.");
                return;
            }

            string sql = @"
INSERT INTO dbo.Emission_Custom
(
    DataType,
    fileId,
    rowNumber,
    nodeReference,
    date,
    evidenceSourceDocument,
    efCO2,
    tCO2,
    efCH4,
    tCH4,
    efN2O,
    tN2O,
    scEFCO2,
    sctCO2,
    tdEFCO2,
    tdtCO2,
    tdEFCH4,
    tdtCH4,
    tdEFN2O,
    tdtN2O,
    scTDEFCO2,
    scTDtCO2,
    outOfScopeEFCO2,
    outofscopetCO2,
    mbEFCO2,
    mbtCO2,
    mbEFCH4,
    mbtCH4,
    mbEFN2O,
    mbtN2O,
    mbSCEFCO2,
    mbSCtCO2,
    mbTDEFCO2,
    mbTDtCO2,
    mbSCTDEFCO2,
    mbSCTDtCO2,
    mbOutOfScopeEFCO2,
    mbOutOfScopetCO2,
    emissionsFactorSource,
    gwp
)
VALUES
(
    @DataType,
    @fileId,
    @rowNumber,
    @nodeReference,
    @date,
    @evidenceSourceDocument,
    @efCO2,
    @tCO2,
    @efCH4,
    @tCH4,
    @efN2O,
    @tN2O,
    @scEFCO2,
    @sctCO2,
    @tdEFCO2,
    @tdtCO2,
    @tdEFCH4,
    @tdtCH4,
    @tdEFN2O,
    @tdtN2O,
    @scTDEFCO2,
    @scTDtCO2,
    @outOfScopeEFCO2,
    @outofscopetCO2,
    @mbEFCO2,
    @mbtCO2,
    @mbEFCH4,
    @mbtCH4,
    @mbEFN2O,
    @mbtN2O,
    @mbSCEFCO2,
    @mbSCtCO2,
    @mbTDEFCO2,
    @mbTDtCO2,
    @mbSCTDEFCO2,
    @mbSCTDtCO2,
    @mbOutOfScopeEFCO2,
    @mbOutOfScopetCO2,
    @emissionsFactorSource,
    @gwp
)";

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
                    "Custom Emission records inserted: {Inserted}",
                    inserted);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(
                    ex,
                    "Custom Emission insertion failed. Rows attempted: {Count}",
                    rows.Count);

                throw;
            }
        }

        //Input Loader

        public async Task InsertCustomInputs(
    List<InputRecord> rows,
    int fileId)
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                const string insertSql = @"
INSERT INTO dbo.EnvironmentInput_Custom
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

                int inserted = 0;

                if (rows.Count > 0)
                {
                    inserted = await con.ExecuteAsync(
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
                        transaction: transaction,
                        commandTimeout: 300);
                }

                transaction.Commit();

                Log.Information(
                    "Custom FileId {FileId}: {Count} input records committed.",
                    fileId,
                    inserted);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(ex,
                    "Custom Input insertion failed for FileId {FileId}.",
                    fileId);

                throw;
            }
        }



    }


}
