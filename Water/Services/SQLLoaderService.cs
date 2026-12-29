using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Water_extraction.Models;

namespace Water_extraction.Services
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


        public async Task TruncateWaterTablesAsync()
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.EnvironmentInput_Water;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Consumption_Water;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Emission_Water;",
                    transaction: transaction);

                transaction.Commit();

                Console.WriteLine("All Water tables truncated successfully.");
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

      
        public async Task<List<FileRecord>> GetWaterFilesAsync()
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

        public async Task InsertWaterConsumption(List<ConsumptionRecord> rows)
        {
            using var con = GetConnection();

            Console.WriteLine($"Water Consumption rows to load: {rows.Count}");

            if (rows.Count == 0)
            {
                Console.WriteLine("No Water Consumption records to insert.");
                return;
            }

            string sql = @"
INSERT INTO dbo.Consumption_Water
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
    Consumption,
    ConsumptionUnits,
    Comments,
    MeterSerialNumber,
    Cost,
    Currency,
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
    @Consumption,
    @ConsumptionUnits,
    @Comments,
    @MeterSerialNumber,
    @Cost,
    @Currency,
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
                    $"Water Consumption records inserted: {inserted}");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Console.WriteLine(
                    $"Water Consumption insertion failed: {ex.Message}");

                throw;
            }
        }

        

        //Emission
        public async Task InsertWaterEmissions(List<EmissionRecord> rows)
        {
            using var con = GetConnection();

            Console.WriteLine($"Water Emission rows to load: {rows.Count}");

            if (rows.Count == 0)
            {
                Console.WriteLine("No Water Emission records to insert.");
                return;
            }

            string sql = @"
INSERT INTO dbo.Emission_Water
(
    FileId,
    RowNumber,
    NodeReference,
    [Date],
    MarketbasedEmissionsFactorkgCO2units,
    MarketbasedEmissionsCO2e,
    MarketbasedEmissionsCO2eunits,
    EfCO2,
    tCO2e,
    EmissionsFactorSource,
    Publication,
    DataType
)
VALUES
(
    @FileId,
    @RowNumber,
    @NodeReference,
    @Date,
    @MarketbasedEmissionsFactorkgCO2units,
    @MarketbasedEmissionsCO2e,
    @MarketbasedEmissionsCO2eunits,
    @EfCO2,
    @tCO2e,
    @EmissionsFactorSource,
    @Publication,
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

                Console.WriteLine(
                    $"Water Emission records inserted: {inserted}");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Console.WriteLine(
                    $"Water Emission insertion failed: {ex.Message}");

                throw;
            }
        }


        public async Task InsertWaterInputs(
    List<InputRecord> rows,
    int fileId)
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                string insertSql = @"
INSERT INTO dbo.EnvironmentInput_Water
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
