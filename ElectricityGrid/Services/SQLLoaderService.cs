using Dapper;
using Electricity_grid_extraction.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Serilog;
using System.Globalization;
using System.Text.Json;

namespace Electricity_grid_extraction.Services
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

        public async Task TruncateElectricityGridTables()
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.EnvironmentInput_ElectricityGrid;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Consumption_ElectricityGrid;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Emission_ElectricityGrid;",
                    transaction: transaction);

                transaction.Commit();

                Log.Information("All Electricity Grid tables truncated successfully.");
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
        public async Task InsertElectricityGridInputs(
      List<InputRecord> rows,
      int fileId)
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                string insertSql = @"
INSERT INTO dbo.EnvironmentInput_ElectricityGrid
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
                    $"Electricity Grid FileId {fileId}: {rows.Count} rows inserted.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Information(
                    $"Electricity Grid Input insertion failed for FileId {fileId}: {ex.Message}");

                throw;
            }
        }


        public async Task InsertElectricityGridEmission(List<EmissionRecord> rows)
        {
            if (rows == null || rows.Count == 0)
            {
                Log.Information("No Electricity Grid emission records to insert.");
                return;
            }

            using var con = GetConnection();

            Log.Information(
                "Electricity Grid emission rows to load: {Count}", rows.Count);

            string sql = @"
INSERT INTO dbo.Emission_ElectricityGrid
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
    marketbasedEmissionsCO2e,
    marketbasedEmissionsCO2eunits,
    gridElectricityType,
    dataQuality,
    mpans,
    climateChangeLevyCCL,
    crcCost,
    cost,
    currency,
    tagIdentifier,
    evidenceSourceDocument,
    instrumentType,
    marketbasedEmissionsFactorkgCO2units,
    efCO2,
    tCO2,
    efCH4,
    tCH4,
    efN2O,
    tN2O,
    tCO2e,
    supplyChainEFCO2,
    sctCO2,
    transmissionEFCO2,
    transtCO2,
    transmissionEFCH4,
    transtCH4,
    transmissionEFN2O,
    transtN2O,
    transmissionSCEFCO2,
    transSCtCO2,
    totaltCO2e,
    emissionsFactorSource,
    mappedFERAfactors,
    publication,
    gwp,
    totalMarketbasedtCO2e,
    residualMixEmissionsFactorSource,
    residualMixEF,
    residualMixtCO2e,
    comments,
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
    @marketbasedEmissionsCO2e,
    @marketbasedEmissionsCO2eunits,
    @gridElectricityType,
    @dataQuality,
    @mpans,
    @climateChangeLevyCCL,
    @crcCost,
    @cost,
    @currency,
    @tagIdentifier,
    @evidenceSourceDocument,
    @instrumentType,
    @marketbasedEmissionsFactorkgCO2units,
    @efCO2,
    @tCO2,
    @efCH4,
    @tCH4,
    @efN2O,
    @tN2O,
    @tCO2e,
    @supplyChainEFCO2,
    @sctCO2,
    @transmissionEFCO2,
    @transtCO2,
    @transmissionEFCH4,
    @transtCH4,
    @transmissionEFN2O,
    @transtN2O,
    @transmissionSCEFCO2,
    @transSCtCO2,
    @totaltCO2e,
    @emissionsFactorSource,
    @mappedFERAfactors,
    @publication,
    @gwp,
    @totalMarketbasedtCO2e,
    @residualMixEmissionsFactorSource,
    @residualMixEF,
    @residualMixtCO2e,
    @comments,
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
                    "Electricity Grid emission records inserted: {Inserted}",
                    inserted);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(
                    ex,
                    "Electricity Grid emission insertion failed. Rows attempted: {Count}",
                    rows.Count);

                throw;
            }
        }

        //Consumption


        public async Task InsertElectricityGridConsumption(List<ConsumptionRecord> rows)
        {
            using var con = GetConnection();

            Log.Information(
                "Electricity Grid Consumption rows to load: {Count}", rows.Count);

            if (rows.Count == 0)
            {
                Log.Information("No Electricity Grid Consumption records to insert.");
                return;
            }

            string sql = @"
INSERT INTO dbo.Consumption_ElectricityGrid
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
    GridElectricityType,
    Consumption,
    ConsumptionUnits,
    ElectricitySold,
    ElectricitySoldUnits,
    DataQuality,
    MPANs,
    ClimateChangeLevyCCL,
    CRCCost,
    Cost,
    Currency,
    TagIdentifier,
    EvidenceSourceDocument,
    InstrumentType,
    ConsumptionLabel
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
    @GridElectricityType,
    @Consumption,
    @ConsumptionUnits,
    @ElectricitySold,
    @ElectricitySoldUnits,
    @DataQuality,
    @MPANs,
    @ClimateChangeLevyCCL,
    @CRCCost,
    @Cost,
    @Currency,
    @TagIdentifier,
    @EvidenceSourceDocument,
    @InstrumentType,
    @ConsumptionLabel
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
                    "Electricity Grid Consumption records inserted: {Inserted}",
                    inserted);
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(
                    ex,
                    "Electricity Grid Consumption insertion failed. Rows attempted: {Count}",
                    rows.Count);

                throw;
            }
        }


    }


}
