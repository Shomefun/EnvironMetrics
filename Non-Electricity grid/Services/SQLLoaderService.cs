using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Non_electricity_extraction.Models;
using Serilog;
using System.Globalization;
using System.Text.Json;

namespace Non_electricity_extraction.Services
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
      public async Task TruncateElectricityNonGridTables()
      {
         using var con = GetConnection();
         await con.OpenAsync();

         using var transaction = con.BeginTransaction();

         try
         {
            await con.ExecuteAsync(
                "TRUNCATE TABLE dbo.EnvironmentInput_NonGridElectricity;",
                transaction: transaction);

            await con.ExecuteAsync(
                "TRUNCATE TABLE dbo.[Consumption_NonGridElectricity];",
                transaction: transaction);

            await con.ExecuteAsync(
                "TRUNCATE TABLE dbo.[Emission_NonGridElectricity];",
                transaction: transaction);

            transaction.Commit();

            Log.Information("All Non grid electricity tables truncated successfully.");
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

      //Emission Insert
      public async Task InsertElectricityNonGridEmissions(
    List<EmissionRecord> rows)
      {
         using var con = GetConnection();

         Log.Information($"Rows to load: {rows.Count}");

         string sql = @"
INSERT INTO dbo.Emission_NonGridElectricity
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
    ElectricityNonGridType,
    MeterSerialNumber,
    Cost,
    Currency,
    TagIdentifier,
    EvidenceSourceDocument,
    InstrumentType,
    Comments,
    ConsumptionLabel,
    MarketBasedEmissionsFactorkgCO2Units,
    MarketBasedEmissionsCO2e,
    MarketBasedEmissionsCO2eUnits,
    EfCO2,
    tCO2,
    EfCH4,
    tCH4,
    EfN2O,
    tN2O,
    tCO2e,
    BiofuelEFCO2,
    BiofueltCO2e,
    OutOfScopeEFCO2,
    OutOfScopetCO2e,
    SupplyChainEFCO2,
    SupplyChaintCO2e,
    BiofuelSCEFCO2,
    BiofuelSCtCO2e,
    TotaltCO2e,
    EmissionsFactorSource,
    Publication,
    GWP,
    DataType,
CreatedDate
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
    @electricityNonGridType,
    @meterSerialNumber,
    @cost,
    @currency,
    @tagIdentifier,
    @evidenceSourceDocument,
    @instrumentType,
    @comments,
    @consumptionLabel,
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
    @biofueltCO2e,
    @outofScopeEFCO2,
    @outofScopetCO2e,
    @supplyChainEFCO2,
    @supplyChaintCO2e,
    @biofuelSCEFCO2,
    @biofuelSCtCO2e,
    @totaltCO2e,
    @emissionsFactorSource,
    @publication,
    @gwp,
    @DataType,
GETDATE()
)";

         int inserted = await con.ExecuteAsync(sql, rows);

         Log.Information($"Inserted rows: {inserted}");
      }
      
      //Consumption


      public async Task InsertElectricityNonGridConsumption(
   List<ConsumptionRecord> rows)
      {
         using var con = GetConnection();

         Log.Information($"Rows to load: {rows.Count}");

         string sql = @"
INSERT INTO dbo.Consumption_NonGridElectricity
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
    ElectricityNonGridType,
    ElectricityProduced,
    ElectricityProducedUnits,
    ElectricityConsumed,
    ElectricityConsumedUnits,
    ElectricitySold,
    ElectricitySoldUnits,
    SaleValueforElectricity,
    ElectricitySaleCurrency,
    MeterSerialNumber,
    SubsidyROCFITreceivedCRCOnly,
    ClimateChangeLevyCCL,
    CRCCost,
    Cost,
    Currency,
    TagIdentifier,
    EvidenceSourceDocument,
    InstrumentType,
    Comments,
    ConsumptionLabel,
    DataType,
    CreatedDate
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
    @electricityNonGridType,
    @electricityProduced,
    @electricityProducedUnits,
    @electricityConsumed,
    @electricityConsumedUnits,
    @electricitySold,
    @electricitySoldUnits,
    @saleValueforElectricity,
    @electricitySaleCurrency,
    @meterSerialNumber,
    @subsidyROCFITreceivedCRCOnly,
    @climateChangeLevyCCL,
    @crcCost,
    @cost,
    @currency,
    @tagIdentifier,
    @evidenceSourceDocument,
    @instrumentType,
    @comments,
    @consumptionLabel,
    @DataType,
    GETDATE()
)";

         int inserted = await con.ExecuteAsync(sql, rows);

         Log.Information($"Inserted rows: {inserted}");
      }

      //Input Loader
      public async Task InsertElectricityNonGridInputs(
          List<InputRecord> rows, int fileId)
      {
         using var con = GetConnection();

         await con.OpenAsync();

         using var transaction = con.BeginTransaction();

         try
         {
            Log.Information($"Rows to load: {rows.Count}");

            string insertSql = @"
    INSERT INTO dbo.EnvironmentInput_NonGridElectricity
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
               var parameters = rows.Select(item => new
               {
                  FileId = fileId,
                  item.RowNumber,
                  item.FieldName,
                  item.StringValue,
                  item.DecimalValue,
                  item.IntegerValue,
                  DateValue = item.DateValue?.ToString(
                       "O",
                       CultureInfo.InvariantCulture)
               }).ToList();

               int inserted = await con.ExecuteAsync(
                   insertSql,
                   parameters,
                   transaction);

               Log.Information($"Inserted rows: {inserted}");
            }

            transaction.Commit();

            Log.Information(
                $"Electricity Non-Grid FileId {fileId}: " +
                $"{rows.Count} records committed.");
         }
         catch
         {
            transaction.Rollback();
            throw;
         }
      }
   }
   }
