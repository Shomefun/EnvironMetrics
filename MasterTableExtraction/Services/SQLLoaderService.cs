using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Master_Table_Extraction.Models;
using Serilog;


namespace Master_Table_Extraction.Services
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

        // Nodes Insert
        public async Task InsertNodes(List<Node> nodes)
        {
            if (nodes == null || nodes.Count == 0)
            {
                throw new InvalidOperationException(
                    "No Nodes provided. Existing table preserved.");
            }

            const string sql = @"
INSERT INTO dbo.Master_Nodes
(
    NodeId,
    NodeName,
    StartDate,
    EndDate,
    City,
    Location,
    Postcode,
    NodeLabels,
    CreatedDate
    )
VALUES
(
    @NodeId,
    @NodeName,
    @StartDate,
    @EndDate,
    @City,
    @Location,
    @PostCode,
    @NodeLabels,
    SYSDATETIME()
    
);";

            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {

                var parameters = nodes.Select(node => new
                {
                    node.NodeId,
                    node.NodeName,
                    node.StartDate,
                    node.EndDate,
                    node.City,
                    node.Location,
                    node.PostCode,

                    NodeLabels = node.NodeLabels == null
        ? null
        : string.Join(", ", node.NodeLabels)
                }).ToList();

                int inserted = await con.ExecuteAsync(
                    sql,
                    parameters,
                    transaction: transaction,
                    commandTimeout: 300);

                transaction.Commit();

                Log.Information(
                    $"Master Nodes inserted: {inserted}");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(ex,"Master Nodes insertion failed.");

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


        // Datasource insert
        public async Task ReplaceMasterDatasourcesAsync(
    List<DataSource> datasources)
        {
            if (datasources == null || datasources.Count == 0)
            {
                throw new InvalidOperationException(
                    "No Datasources provided. Existing table preserved.");
            }

            const string sql = @"
INSERT INTO dbo.Master_Datasources
(
    DatasourceId,
    DatasourceName,
    NodeName,
    Country,
    EmissionType,
    EmissionFactorSource,
    ParentNodeId,
    ParentReferenceNumber,
    Scope,
    GHGScope3Category,
    CreatedDate
)
VALUES
(
    @DataSourceId,
    @DataSourceName,
    @NodeName,
    @Country,
    @EmissionType,
    @EmissionFactorSource,
    @ParentNodeId,
    @ParentReferenceNumber,
    @Scope,
    @GHGScope3Category,
    SYSDATETIME()
);";

            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
               
                int inserted = await con.ExecuteAsync(
                    sql,
                    datasources,
                    transaction: transaction,
                    commandTimeout: 300);

                transaction.Commit();

                Log.Information(
                    $"Master Datasources inserted: {inserted}");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(ex,"Master Datasources insertion failed.");

                throw;
            }
        }


        //Files insert
        public async Task InsertEnvironmentFiles(List<FileRecord> files)
        {
            if (files.Count == 0)
            {
                Log.Warning("No environment files provided for insertion.");
                return;
            }

            const string sql = @"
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
    FileStatus,
    CreatedDate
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
    @FileStatus,
    SYSDATETIME()
);";

            
            var parameters = files.Select(file => new
            {
                file.FileId,
                file.NodeId,
                file.DataSourceId,
                file.FileName,
                file.ActivityType,
                file.FromDate,
                file.ToDate,
                DateUpdated = file.DateUpdated?.ToString("O"),
                file.FileStatus
            }).ToList();

            using var con = GetConnection();

            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                int inserted = await con.ExecuteAsync(
                    sql,
                    parameters,
                    transaction: transaction,
                    commandTimeout: 300);

                transaction.Commit();

                Log.Information(
                    $"Environment file records inserted: {inserted}");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(ex,"Environment file insertion failed.");

                throw;
            }
        }


        // Getting Fileid
        public async Task<List<FileRecord>> GetFileID()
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

        // Truncate tables
        public async Task TruncateMasterTablesAsync()
        {
            using var con = GetConnection();
            await con.OpenAsync();

            using var transaction = con.BeginTransaction();

            try
            {
                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Master_Nodes;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Master_Datasources;",
                    transaction: transaction);

                await con.ExecuteAsync(
                    "TRUNCATE TABLE dbo.Master_EnvironmentFiles;",
                    transaction: transaction);

                transaction.Commit();

                Log.Information(
                    "All Master tables truncated successfully.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                Log.Error(ex,"Master table truncation failed.");

                throw;
            }
        }
    }
}




       

    
