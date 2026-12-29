using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using Fugitives_extraction.Models;
using Fugitives_Extraction.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Text.Json;
using Serilog;

namespace Fugitives_extraction.Services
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

        public async Task TruncateFugitivesTables()
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.EnvironmentInput_Fugitives;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Consumption_Fugitives;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Emission_Fugitives;",
                    transaction: transaction);

                transaction.Commit();

                Log.Information("All Fugitives tables truncated successfully.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(ex,
                    "Fugitives table truncation failed.");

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

        public async Task InsertFugitivesEmissions(
     List<EmissionRecord> rows)
        {
            using var con = GetConnection();

            Console.WriteLine($"Rows to load: {rows.Count}");

            if (rows.Count == 0)
            {
                Log.Information("No Fugitives Emission records to insert.");
                return;
            }

            string sql = @"
INSERT INTO dbo.Emission_Fugitives
(
    NodeId,
    NodeName,
    NodeReference,
    DataSourceName,
    EstimationCategory,
    [Date],
    FileId,
    RowNumber,
    Scope,
    Scope3,
    MarketBasedEmissionsCO2e,
    MarketBasedEmissionsCO2eUnits,
    EfCO2e,
    TCO2e,
    EmissionsFactorSource,
    Publication,
    Gwp,
    DataType
)
VALUES
(
    @NodeId,
    @NodeName,
    @NodeReference,
    @DataSourceName,
    @EstimationCategory,
    @Date,
    @FileId,
    @RowNumber,
    @Scope,
    @Scope3,
    @marketBasedEmissionsCO2e,
    @marketBasedEmissionsCO2eUnits,
    @EfCO2e,
    @TCO2e,
    @EmissionsFactorSource,
    @publication,
    @gwp,
    @DataType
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
                    "Fugitives Emission records inserted: {Inserted}",
                    inserted);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(
                    ex,
                    "Fugitives Emission insertion failed. Rows attempted: {Count}",
                    rows.Count);

                throw;
            }
        }
       

        //Consumption


        public async Task InsertFugitivesConsumption(
     List<ConsumptionRecord> rows)
        {
            using var con = GetConnection();

            Console.WriteLine($"Rows to load: {rows.Count}");

            if (rows.Count == 0)
            {
                Log.Information("No Fugitives Consumption records to insert.");
                return;
            }

            string sql = @"
INSERT INTO dbo.Consumption_Fugitives
(
    NodeId,
    NodeName,
    NodeReference,
    DataSourceName,
    EstimationCategory,
    [Date],
    FileId,
    RowNumber,
    Scope,
    Scope3,
    Consumption,
    ConsumptionUnits,
    Comments,
    ActivityType,
    TypeOfEquipment,
    NumberOfUnits,
    EquipmentChargeCapacity,
    EquipmentChargeCapacityUnits,
    ChargeRefrigerantAmount,
    ChargeRefrigerantAmountUnits,
    ServicingRefrigerantAmount,
    ServicingRefrigerantAmountUnits,
    RecoveredRefrigerantAmount,
    RecoveredRefrigerantAmountUnits,
    ComplianceCompleted,
    DataQuality,
    SystemID,
    MeterID,
    Cost,
    Currency,
    TagIdentifier,
    EvidenceSourceDocument,
    InstrumentType,
    DataType
)
VALUES
(
    @NodeId,
    @NodeName,
    @NodeReference,
    @DataSourceName,
    @EstimationCategory,
    @Date,
    @FileId,
    @RowNumber,
    @Scope,
    @Scope3,
    @Consumption,
    @ConsumptionUnits,
    @comments,
    @activityType,
    @typeOfEquipment,
    @numberOfUnits,
    @equipmentChargeCapacity,
    @equipmentChargeCapacityUnits,
    @chargeRefrigerantAmount,
    @chargeRefrigerantAmountUnits,
    @servicingRefrigerantAmount,
    @servicingRefrigerantAmountUnits,
    @recoveredRefrigerantAmount,
    @recoveredRefrigerantAmountUnits,
    @complianceCompleted,
    @dataQuality,
    @systemID,
    @meterID,
    @cost,
    @currency,
    @tagIdentifier,
    @evidenceSourceDocument,
    @instrumentType,
    @DataType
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
                    "Fugitives Consumption records inserted: {Inserted}",
                    inserted);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(
                    ex,
                    "Fugitives Consumption insertion failed. Rows attempted: {Count}",
                    rows.Count);

                throw;
            }
        }


        //Input Loader

        public async Task InsertFugitivesInputs(
    List<InputRecord> rows,
    int fileId)
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                const string insertSql = @"
INSERT INTO dbo.EnvironmentInput_Fugitives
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
                    "Fugitives FileId {FileId}: {Count} input records committed.",
                    fileId,
                    inserted);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(ex,
                    "Fugitives Input insertion failed for FileId {FileId}.",
                    fileId);

                throw;
            }
        }



    }


}
