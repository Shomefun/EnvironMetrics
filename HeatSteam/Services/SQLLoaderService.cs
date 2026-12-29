using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Heat_Steam.Models;

namespace Heat_Steam.Services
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

        public async Task TruncateHeatnsteamTablesAsync()
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.EnvironmentInput_HeatAndSteam;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Consumption_HeatAndSteam;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Emission_HeatAndSteam;",
                    transaction: transaction);

                transaction.Commit();

                Console.WriteLine("All HeatnSteam tables truncated successfully.");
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

        public async Task InsertHeatConsumption(List<ConsumptionRecord> rows)
        {
            using var con = GetConnection();

            Console.WriteLine($"Heat Consumption rows to load: {rows.Count}");

            if (rows.Count == 0)
            {
                Console.WriteLine("No Heat Consumption records to insert.");
                return;
            }

            string sql = @"
INSERT INTO dbo.Consumption_HeatAndSteam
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
    DataType,
    ConsumptionLabel,
    HeatConsumed,
    HeatConsumedUnits,
    Comments,
    Biofuel,
    MeterSerialNumber,
    ClimateChangeLevyCCL,
    CrcCost,
    Cost,
    Currency,
    DataQuality,
    TagIdentifier,
    EvidenceSourceDocument,
    InstrumentType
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
    @DataType,
    @ConsumptionLabel,
    @HeatConsumed,
    @HeatConsumedUnits,
    @Comments,
    @Biofuel,
    @MeterSerialNumber,
    @ClimateChangeLevyCCL,
    @CrcCost,
    @Cost,
    @Currency,
    @DataQuality,
    @TagIdentifier,
    @EvidenceSourceDocument,
    @InstrumentType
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

                Console.WriteLine(
                    $"Heat Consumption records inserted: {inserted}");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Console.WriteLine(
                    $"Heat Consumption insertion failed: {ex.Message}");

                throw;
            }
        }
        //Emission


        // Inside your SqlLoader class:
        public async Task InsertHeatAndSteamEmissions(
    List<EmissionRecord> rows)
    {
        using var con = GetConnection();

        Console.WriteLine($"Rows to load: {rows.Count}");

        string sql = @"
INSERT INTO dbo.Emission_HeatAndSteam
(
    FileId,
    RowNumber,
    NodeReference,
    [Date],
    marketbasedEmissionsFactorkgCO2units,
    marketbasedEmissionsCO2e,
    marketbasedEmissionsCO2eunits,
    efCO2,
    tCO2,
    efCH4,
    tCH4,
    efN2O,
    tN2O,
    tCO2e,
    biofuelEFCO2,
    biofueltCO2,
    outofScopeEFCO2,
    outofScopetCO2,
    supplyChainEFCO2,
    SupplyChainCO2,
    BiofuelSCEFCO2,
    BiofuelSCtCO2,
    efficiencySCEFCO2,
    efficiencySCtCO2,
    scope3TransEFCO2,
    scope3TranstCO2,
    scope3TransEFCH4,
    scope3TranstCH4,
    scope3TransEFNO2,
    scope3TranstNO2,
    scope3SCTransEFCO2,
    scope3SCTranstCO2,
    totaltCO2e,
    emissionsFactorSource,
    mappedFERAfactors,
    publication,
    gwp,
    FuelType,
    HeatType
)
VALUES
(
    @FileId,
    @RowNumber,
    @NodeReference,
    @Date,
    @marketbasedEmissionsFactorkgCO2units,
    @marketbasedEmissionsCO2e,
    @marketbasedEmissionsCO2eunits,
    @efCO2,
    @tCO2,
    @efCH4,
    @tCH4,
    @efN2O,
    @tN2O,
    @tCO2e,
    @biofuelEFCO2,
    @biofueltCO2,
    @outofScopeEFCO2,
    @outofScopetCO2,
    @supplyChainEFCO2,
    @SupplyChainCO2,
    @BiofuelSCEFCO2,
    @BiofuelSCtCO2,
    @efficiencySCEFCO2,
    @efficiencySCtCO2,
    @scope3TransEFCO2,
    @scope3TranstCO2,
    @scope3TransEFCH4,
    @scope3TranstCH4,
    @scope3TransEFNO2,
    @scope3TranstNO2,
    @scope3SCTransEFCO2,
    @scope3SCTranstCO2,
    @totaltCO2e,
    @emissionsFactorSource,
    @mappedFERAfactors,
    @publication,
    @gwp,
    @FuelType,
    @HeatType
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

            Console.WriteLine(
                $"Heat & Steam emission records inserted: {inserted}");
        }
        catch (Exception ex)
        {
            transaction.Rollback();

            Console.WriteLine(
                $"Heat & Steam emission insertion failed: {ex.Message}");

            throw;
        }
    }

        //Input Loader
        public async Task InsertHeatnSteamInputs(
        List<InputRecord> rows,
        int fileId)
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                string insertSql = @"
INSERT INTO dbo.EnvironmentInput_HeatAndSteam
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

                Console.WriteLine(
                    $"Water FileId {fileId}: {rows.Count} rows inserted.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Console.WriteLine(
                    $"Water Input insertion failed for FileId {fileId}: {ex.Message}");

                throw;
            }
        }


    }
}
