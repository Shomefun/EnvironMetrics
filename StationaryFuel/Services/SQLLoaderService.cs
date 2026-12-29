using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Serilog;
using Stationary_Fuel_extraction.Models;
using System.Data;
using System.Globalization;
using System.Text.Json;

namespace Stationary_Fuel_extraction.Services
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


        public async Task TruncateStationaryFuelTablesAsync()
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.EnvironmentInput_StationaryFuel;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Consumption_StationaryFuel;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Emission_StationaryFuel;",
                    transaction: transaction);

                transaction.Commit();

                Log.Information("All HeatnSteam tables truncated successfully.");
            }
            catch (Exception ex)
            {
                transaction.Rollback(); 

                Log.Error(ex,
                    "Stationary Fuel table truncation failed.");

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

        public async Task InsertStationaryFuelEmissions(
            List<EmissionRecord> rows)
        {
            using var con = GetConnection();

            Log.Information(
                "Stationary Fuel Emission rows to load: {Count}",
                rows.Count);

            if (rows.Count == 0)
            {
                Log.Information("No Stationary Fuel Emission records to insert.");
                return;
            }

            string sql = @"
INSERT INTO dbo.Emission_StationaryFuel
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
    MarketbasedEmissionsCO2e,
    MarketbasedEmissionsCO2eunits,
    marketbasedEmissionsFactorkgCO2units,
    FuelType,
    Biofuel,
    SystemID,
    Mprn,
    ClimateChangeLevyCCL,
    CrcCost,
    TagIdentifier,
    EvidenceSourceDocument,
    InstrumentType,
    EfCO2,
    TCO2,
    EfCH4,
    TCH4,
    EfN2O,
    TN2O,
    TCO2e,
    BiofuelEFCO2,
    BiofuelTCO2e,
    OutofScopeEFCO2,
    OutofScopeTCO2e,
    SupplyChainEFCO2,
    SupplyChainTCO2e,
    BiofuelSCEFCO2,
    BiofuelSCTCO2e,
    TotalTCO2e,
    EmissionsFactorSource,
    MappedFERAfactors,
    Publication,
    Gwp,
    ConsumptionLabel,
    Modelled,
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
    @MarketbasedEmissionsCO2e,
    @MarketbasedEmissionsCO2eunits,
    @MarketbasedEmissionsFactorkgCO2units,
    @FuelType,
    @Biofuel,
    @SystemID,
    @Mprn,
    @ClimateChangeLevyCCL,
    @CrcCost,
    @TagIdentifier,
    @EvidenceSourceDocument,
    @InstrumentType,
    @EfCO2,
    @TCO2,
    @EfCH4,
    @TCH4,
    @EfN2O,
    @TN2O,
    @TCO2e,
    @BiofuelEFCO2,
    @BiofuelTCO2e,
    @OutofScopeEFCO2,
    @OutofScopeTCO2e,
    @SupplyChainEFCO2,
    @SupplyChainTCO2e,
    @BiofuelSCEFCO2,
    @BiofuelSCTCO2e,
    @TotalTCO2e,
    @EmissionsFactorSource,
    @MappedFERAfactors,
    @Publication,
    @Gwp,
    @ConsumptionLabel,
    @Modelled,
    @DataType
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
                    "Stationary Fuel Emission records inserted: {Inserted}",
                    inserted);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(
                    ex,
                    "Stationary Fuel Emission insertion failed. Rows attempted: {Count}",
                    rows.Count);

                throw;
            }
        }
       

        //Consumption
        public async Task InsertStationaryFuelConsumption(List<ConsumptionRecord> rows)
        {
            using var con = GetConnection();

            Log.Information(
                "Stationary Fuel Consumption rows to load: {Count}", rows.Count);

            if (rows.Count == 0)
            {
                Log.Information("No Stationary Fuel Consumption records to insert.");
                return;
            }

            string sql = @"
INSERT INTO dbo.Consumption_StationaryFuel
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
    FuelType,
    ConsumptionLabel,
    Consumption,
    ConsumptionUnits,
    Comments,
    Cost,
    Currency,
    EvidenceSourceDocument,
    InstrumentType,
    TagIdentifier,
    BiofuelPercentage,
    SystemId,
    MPRN,
    ClimateChangeLevyCCL,
    CRCCost,
    BreakDownValue,
    Modelled,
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
    @FuelType,
    @ConsumptionLabel,
    @Consumption,
    @ConsumptionUnits,
    @Comments,
    @Cost,
    @Currency,
    @EvidenceSourceDocument,
    @InstrumentType,
    @TagIdentifier,
    @BiofuelPercentage,
    @SystemId,
    @MPRN,
    @ClimateChangeLevyCCL,
    @CRCCost,
    @BreakDownValue,
    @Modelled,
    @DataType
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
                    "Stationary Fuel Consumption records inserted: {Inserted}",
                    inserted);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(
                    ex,
                    "Stationary Fuel Consumption insertion failed. Rows attempted: {Count}",
                    rows.Count);

                throw;
            }
        }
        //Input Loader
    
        public async Task InsertStationaryFuelInputs(
    List<InputRecord> rows,
    int fileId)
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                const string insertSql = @"
INSERT INTO dbo.EnvironmentInput_StationaryFuel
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
                    "Stationary Fuel FileId {FileId}: {Count} input records committed.",
                    fileId,
                    inserted);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(ex,
                    "Stationary Fuel Input insertion failed for FileId {FileId}.",
                    fileId);

                throw;
            }
        }


    }


    }
