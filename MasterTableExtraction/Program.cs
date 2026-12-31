using Master_Table_Extraction.Models;
using Master_Table_Extraction.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using Serilog;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

// ---------- Serilog Setup ----------

var runId = $"{DateTime.Now:yyyyMMdd-HHmmss-fff}";

var logPath = Path.Combine(

    "Logs",

    $"Master_table-extraction-{runId}.log");



Log.Logger = new LoggerConfiguration()

     .MinimumLevel.Information()
    .WriteTo.Console(
        outputTemplate:
            "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")

    .WriteTo.File(

        logPath,

        retainedFileCountLimit: 30,

        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")

    .CreateLogger();


AppDomain.CurrentDomain.UnhandledException += (_, e) =>
    Log.Fatal(e.ExceptionObject as Exception, "Unhandled exception terminated the process.");

var services = new ServiceCollection();

services.AddSingleton<IConfiguration>(configuration);
services.AddTransient<ApiService>();
services.AddTransient<SQLLoaderService>();

using var provider = services.BuildServiceProvider();

var apiService = provider.GetRequiredService<ApiService>();
var sqlLoader = provider.GetRequiredService<SQLLoaderService>();

var loginLock = new SemaphoreSlim(1, 1);
using var refreshCancellation = new CancellationTokenSource();

string token = string.Empty;

async Task RefreshTokenAsync(string? rejectedToken = null)
{
    await loginLock.WaitAsync();

    try
    {
        if (rejectedToken != null &&
            Volatile.Read(ref token) != rejectedToken)
        {
            return;
        }

        Log.Information(
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Refreshing API token...");

        string newToken = await apiService.Login();

        if (string.IsNullOrWhiteSpace(newToken))
        {
            throw new InvalidOperationException(
                "API login did not return a token.");
        }

        Volatile.Write(ref token, newToken);

        Log.Information(
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] API token refreshed.");
    }
    finally
    {
        loginLock.Release();
    }
}

async Task RefreshTokenPeriodicallyAsync(
    CancellationToken cancellationToken)
{
    using var timer =
        new PeriodicTimer(TimeSpan.FromMinutes(25));

    try
    {
        while (await timer.WaitForNextTickAsync(cancellationToken))
        {
            await RefreshTokenAsync();
        }
    }
    catch (OperationCanceledException)
        when (cancellationToken.IsCancellationRequested)
    {
        // Normal shutdown
    }
}

Task refreshTask = Task.CompletedTask;

try
{

    // =====================================================
    // INITIAL API LOGIN
    // =====================================================

    token = await apiService.Login();

    if (string.IsNullOrWhiteSpace(token))
    {
        throw new InvalidOperationException(
            "API login did not return a token.");
    }

    Log.Information(
        "Initial API login successful. Token retrieved at {Time}.",
        DateTime.Now);

        refreshTask =
        RefreshTokenPeriodicallyAsync(refreshCancellation.Token);

        // =====================================================
        // 1. EXTRACT NODES
        // =====================================================

        Log.Information(
        "\n========== NODES EXTRACTION ==========");

    var nodes = await apiService.GetAllNodes(
        Volatile.Read(ref token));

    if (nodes == null || nodes.Count == 0)
    {
        throw new InvalidOperationException(
            "No Nodes returned from API. Extraction stopped.");
    }

    Log.Information($"Nodes extracted: {nodes.Count}");

    // =====================================================
    // 2. EXTRACT DATASOURCES
    // =====================================================

    Log.Information(
        "\n========== DATASOURCES EXTRACTION ==========");

    var datasources = await apiService.GetAllDatasources(
        Volatile.Read(ref token));

    if (datasources == null || datasources.Count == 0)
    {
        throw new InvalidOperationException(
            "No Datasources returned from API. Extraction stopped.");
    }

    Log.Information(
        $"Datasources extracted: {datasources.Count}");

    // =====================================================
    // 3. TRUNCATE MASTER TABLES ONCE
    // =====================================================


    await sqlLoader.TruncateMasterTablesAsync();

    // =====================================================
    // 4. INSERT NODES
    // =====================================================

    await sqlLoader.InsertNodes(nodes);

    Log.Information(
        "Master Nodes loaded successfully.");

    // =====================================================
    // 5. INSERT DATASOURCES
    // =====================================================

    await sqlLoader.ReplaceMasterDatasourcesAsync(datasources);

    Log.Information(
        "Master Datasources loaded successfully.");

    // =====================================================
    // 6. GET NODE IDS FROM SQL
    // =====================================================

    Log.Information(
        "\n========== FILES EXTRACTION ==========");

    var nodeIds = await sqlLoader.GetNodeIdsAsync();

    if (nodeIds.Count == 0)
    {
        throw new InvalidOperationException(
            "Master_Nodes table did not contain any NodeIds.");
    }

    Log.Information(
        $"NodeIds loaded from SQL: {nodeIds.Count}");

    var allFiles = new List<FileRecord>();

    var skippedNodes = new List<int>();
    var failedNodes = new List<int>();

    // =====================================================
    // 7. EXTRACT FILES FOR EACH NODE
    // =====================================================

    foreach (int nodeId in nodeIds)
    {
        Log.Information(
            $"Getting files for node {nodeId}...");

        try
        {
            var nodeFiles = await apiService.GetFilesForNode(
                nodeId,
                async () =>
                {
                    if (refreshTask.IsFaulted)
                    {
                        await refreshTask;
                    }

                    return Volatile.Read(ref token);
                },
                rejectedToken =>
                    RefreshTokenAsync(rejectedToken)
            );

            allFiles.AddRange(nodeFiles);

            Log.Information(
                $"Node {nodeId}: " +
                $"{nodeFiles.Count} file records retrieved.");
        }
        catch (HttpRequestException ex)
            when (
                ex.StatusCode == HttpStatusCode.BadRequest &&
                ex.Message.Contains(
                    $"Node {nodeId}, page 1:",
                    StringComparison.OrdinalIgnoreCase) &&
                ex.Message.Contains(
                    "NodeId does not belong to the specified ViewId",
                    StringComparison.OrdinalIgnoreCase)
            )
        {
            skippedNodes.Add(nodeId);

            Log.Warning(
    "Skipping NodeId {NodeId}: Node does not belong to ViewId 3.",
    nodeId);
        }
        catch (Exception ex)
        {
            failedNodes.Add(nodeId);

            Log.Error(ex,
                "File extraction failed for NodeId {NodeId}",
                nodeId);
        }
    }

    // =====================================================
    // 8. INSERT ENVIRONMENT FILES
    // =====================================================

    Log.Information(
        $"Total file records retrieved: {allFiles.Count}");

    if (allFiles.Count > 0)
    {
        await sqlLoader.InsertEnvironmentFiles(allFiles);

        Log.Information(
            "Environment file records loaded successfully.");
    }
    else
    {
        Log.Warning("No environment file records retrieved.");
    }

    // =====================================================
    // 9. FINAL SUMMARY
    // =====================================================

    Log.Information(
        "\n========== MASTER EXTRACTION SUMMARY ==========");

    Log.Information($"Nodes: {nodes.Count}");
    Log.Information($"Datasources: {datasources.Count}");
    Log.Information($"Files extracted: {allFiles.Count}");
    Log.Information($"Skipped NodeIds: {skippedNodes.Count}");
    Log.Information($"Failed NodeIds: {failedNodes.Count}");

    if (skippedNodes.Count > 0)
    {
        foreach (int skippedNodeId in skippedNodes)
        {
            Log.Warning(
                "Skipped NodeId {NodeId}: NodeId does not belong to the specified ViewId 3 (HTTP 400).",
                skippedNodeId);
        }
    }

    if (failedNodes.Count > 0)
    {
        Log.Information(
            $"Failed NodeIds: {string.Join(", ", failedNodes)}");
    }

    if (failedNodes.Count > 0)
    {
        Log.Warning(
    "Master file extraction is incomplete. {FailedCount} NodeIds failed.",
    failedNodes.Count);
    }
    Log.Information("\nMaster Extraction Finished.");
}
catch (Exception ex)
{
    Log.Fatal(ex,
        "Master Table Extraction terminated unexpectedly.");

    Environment.ExitCode = 1;
}
finally
{
    refreshCancellation.Cancel();

    try
    {
        await refreshTask;
    }
    catch (Exception ex)
    {
        Log.Error(ex,
            "Token refresh task failed during shutdown.");

        Environment.ExitCode = 1;
    }
    finally
    {
        loginLock.Dispose();
        Log.CloseAndFlush();
    }
}