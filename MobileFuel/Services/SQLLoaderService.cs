using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MobileFuel_extraction.Models;
using Serilog;

namespace MobileFuel_extraction.Services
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

        public async Task TruncateMobileFuelTablesAsync()
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.EnvironmentInput_MobileFuel;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Consumption_MobileFuel;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Emission_MobileFuel;",
                    transaction: transaction);

                transaction.Commit();

                Log.Information("All MobileFuel tables truncated successfully.");
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Getting Nodedid from Nodes DB table
        public async Task<List<int>> GetNodeIdsAsync()
        {
            using var con = GetConnection();

            const string sql = @"
        SELECT DISTINCT NodeId
        FROM dbo.Master_Nodes
        WHERE NodeId IS NOT NULL
        ORDER BY NodeId;";

            await con.OpenAsync();

            var nodeIds = await con.QueryAsync<int>(sql);

            return nodeIds.ToList();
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
        FROM dbo.Master_EnvironmentFiles_Updated
        WHERE FileStatus IN ('Frozen', 'CalculationSuccessful')
          AND FileId IS NOT NULL
          AND NodeId IS NOT NULL
        ORDER BY FileId, NodeId;";

            await con.OpenAsync();

            var files = await con.QueryAsync<FileRecord>(sql);

            return files.ToList();
        }

        public async Task InsertMobileFuelConsumption(List<ConsumptionRecord> rows)
        {
            using var con = GetConnection();

            Log.Information($"MobileFuel Consumption rows to load: {rows.Count}");

            if (rows.Count == 0)
            {
                Log.Information("No MobileFuel Consumption records to insert.");
                return;
            }


            string sql = @"
            INSERT INTO dbo.Consumption_MobileFuel
             (
                NodeId,
                NodeName,
                NodeReference,
                DataSourceName,
                EstimationCategory,
                Date,
                FileId,
                RowNumber,
                Scope,
                DataType,
                ConsumptionLabel,
                Consumption,
                ConsumptionUnits,
                Distance,
                DistanceUnits,
                Comments,
                Biofuel,
                PassengerDistance,
                NumberOfPassengers,
                GoodsVehicleWeight,
                PercentageLaden,
                DepartureDate,
                ReturnDate,
                JourneyType,
                FromCity,
                ToCity,
                FromPostcodeZipcode,
                ToPostcodeZipcode,
                FromCountryCode,
                ToCountryCode,
                TagIdentifier,
                JourneyPurpose,
                VehicleIdentifier,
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
                @Distance,
                @DistanceUnits,
                @Comments,
                @Biofuel,
                @PassengerDistance,
                @NumberOfPassengers,
                @GoodsVehicleWeight,
                @PercentageLaden,
                @DepartureDate,
                @ReturnDate,
                @JourneyType,
                @FromCity,
                @ToCity,
                @FromPostcodeZipcode,
                @ToPostcodeZipcode,
                @FromCountryCode,
                @ToCountryCode,
                @TagIdentifier,
                @JourneyPurpose,
                @VehicleIdentifier,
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

                Log.Information(
                    $"MobileFuel Consumption records inserted: {inserted}");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Information(
                    $"MobileFuel Consumption insertion failed: {ex.Message}");

                throw;
            }
        }

        //Emission
        public async Task InsertMobileFuelEmissions( List<EmissionRecord> rows)
        {
            using var con = GetConnection();
            Log.Information($"Rows to load: {rows.Count}");

            string sql = @"

            INSERT INTO dbo.Emission_MobileFuel
             (
                FileId,
                RowNumber,
                NodeReference,
                Date,
                ModelgCO2ekm,
                marketbasedEmissionsFactorkgCO2units,
                MarketbasedEmissionsCO2e,
                MarketbasedEmissionsCO2eUnits,
                EfCO2,
                TCO2,
                EfCH4,
                TCH4,
                EfN2O,
                TN2O,
                TCO2e,
                BiofuelEFCO2,
                BiofuelTCO2e,
                OutOfScopeEFCO2,
                OutOfScopeTCO2e,
                SupplyChainEFCO2,
                SupplyChainTCO2e,
                BiofuelSCEFCO2,
                BiofuelSCTCO2e,
                ProductionSCEFCO2,
                ProductionSCTCO2e,
                TransmissionEFCO2,
                TransTCO2,
                TransmissionEFCH4,
                TransTCH4,
                TransmissionEFN2O,
                TransTN2O,
                TransmissionSCEFCO2,
                TransSCTCO2,
                ElectricityEFCO2,
                ElectricityTCO2,
                ElectricityEFCH4,
                ElectricityTCH4,
                ElectricityEFN2O,
                ElectricityTN2O,
                TotalTCO2e,
                EmissionsFactorSource,
                MappedFERAFactors,
                Publication,
                GWP
             )
             
            VALUES
            (
                @FileId,
                @RowNumber,
                @NodeReference,
                @Date,
                @ModelgCO2ekm,
                @MarketbasedEmissionsFactorkgCO2units,
                @MarketbasedEmissionsCO2e,
                @MarketbasedEmissionsCO2eUnits,
                @EfCO2,
                @TCO2,
                @EfCH4,
                @TCH4,
                @EfN2O,
                @TN2O,
                @TCO2e,
                @BiofuelEFCO2,
                @BiofuelTCO2e,
                @OutOfScopeEFCO2,
                @OutOfScopeTCO2e,
                @SupplyChainEFCO2,
                @SupplyChainTCO2e,
                @BiofuelSCEFCO2,
                @BiofuelSCTCO2e,
                @ProductionSCEFCO2,
                @ProductionSCTCO2e,
                @TransmissionEFCO2,
                @TransTCO2,
                @TransmissionEFCH4,
                @TransTCH4,
                @TransmissionEFN2O,
                @TransTN2O,
                @TransmissionSCEFCO2,
                @TransSCTCO2,
                @ElectricityEFCO2,
                @ElectricityTCO2,
                @ElectricityEFCH4,
                @ElectricityTCH4,
                @ElectricityEFN2O,
                @ElectricityTN2O,
                @TotalTCO2e,
                @EmissionsFactorSource,
                @MappedFERAFactors,
                @Publication,
                @GWP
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
                    $"MobileFuel Emission records inserted: {inserted}");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Information(
                    $"MobileFuel Emission insertion failed: {ex.Message}");

                throw;
            }
        }


        //Input Loader
        //Input Loader
        // =====================================================
        // MOBILEFUEL INPUT LOADER - DIRECT SQL
        // =====================================================

        public async Task InsertMobileFuelInputs( List<InputRecord> rows, int fileId)
        {
            using var con = GetConnection();

            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                // Delete existing records for this FileId only
                string deleteSql = @"
            DELETE FROM dbo.EnvironmentInput_MobileFuel
            WHERE FileId = @FileId;";

                await con.ExecuteAsync(
                    deleteSql,
                    new { FileId = fileId },
                    transaction);

                // Insert extracted input records
                string insertSql = @"
            INSERT INTO dbo.EnvironmentInput_MobileFuel
            (
                FileId,
                RowNumber,
                FieldName,
                StringValue,
                DecimalValue,
                IntegerValue,
                DateValue,
                CreatedDate
            )
            VALUES
            (
                @FileId,
                @RowNumber,
                @FieldName,
                @StringValue,
                @DecimalValue,
                @IntegerValue,
                @DateValue,
                GETDATE()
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
                            DecimalValue = row.DecimalValue?.ToString(
                                System.Globalization.CultureInfo.InvariantCulture),
                            row.IntegerValue,
                            DateValue = row.DateValue?.ToString()
                        }),
                        transaction);
                }

                transaction.Commit();

                Console.WriteLine(
                    $"Mobile Fuel FileId {fileId}: " +
                    $"{rows.Count} records committed.");
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }


        /*
        // view update
        public async Task InsertOrganisationViewRows(
    List<OrganisationViewRecord> rows)
        {
            using var con = GetConnection();

            Console.WriteLine(
                $"Organisation Rows to load: {rows.Count}");

            string sql = @"

INSERT INTO dbo.Master_OrganisationView_Abbott_Company_View
(
    NodeId,
    Level_1,
    Level_2,
    Level_3,
    Level_4,
    Location,
    Reference,
    Node_End_Date,
    Apportionment_Factor,
    Apportionment_Start,
    Apportionment_End,
    Parent
)
VALUES
(
    @NodeId,
    @Level_1,
    @Level_2,
    @Level_3,
    @Level_4,
    @Location,
    @Reference,
    @Node_End_Date,
    @Apportionment_Factor,
    @Apportionment_Start,
    @Apportionment_End,
    @Parent
)";

            await con.ExecuteAsync(sql, rows);

            Console.WriteLine(
                $"Inserted: {rows.Count}");
        }
*/
        //Files insert
        public async Task InsertFiles(
    List<FileRecord> rows)
        {
            using var con =
                GetConnection();

            Console.WriteLine(
                $"Files to load: {rows.Count}");

            string sql = @"

INSERT INTO dbo.Master_EnvironmentFiles
(
    FileId,
    NodeId,
    DatasourceId,
    FileName,
    ActivityType,
    FromDate,
    ToDate,
    DateUpdated,
    FileStatus
)
VALUES
(
    @FileId,
    @NodeId,
    @DataSourceId,
    @FileName,
    @ActivityType,
    @FromDate,
    @ToDate,
    @DateUpdated,
    @FileStatus
)";

            await con.ExecuteAsync(
                sql,
                rows);

            Console.WriteLine(
                $"Files Inserted: { rows.Count}");
        }
    }


    }
