using Heat_Steam.Services;
using Heat_Steam.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Net;
using System.Text.Json;
using Serilog;


var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

string logDirectory = Path.Combine(AppContext.BaseDirectory, "Logs");
Directory.CreateDirectory(logDirectory);


//----------Serilog Setup----------

//Log.Logger = new LoggerConfiguration()

//    .ReadFrom.Configuration(configuration)

//    .Enrich.FromLogContext()

//    .CreateLogger();



// ---------- Serilog Setup ----------

var runId = $"{DateTime.Now:yyyyMMdd-HHmmss-fff}";

var logPath = Path.Combine(

    "Logs",

    $"Heatnsteam-extraction-{runId}.log");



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

try
{
    Log.Information("Heatnsteam extraction job started.");

    var services = new ServiceCollection();

services.AddTransient<FinalTableService>();

services.AddSingleton<IConfiguration>(configuration);

services.AddTransient<ApiService>();

services.AddTransient<SQLLoaderService>();

var provider = services.BuildServiceProvider();

var apiService =
    provider.GetRequiredService<ApiService>();

var sqlLoader =
    provider.GetRequiredService<SQLLoaderService>();



var loginLock = new SemaphoreSlim(1, 1);
using var refreshCancellation = new CancellationTokenSource();

string token = await apiService.Login();

if (string.IsNullOrWhiteSpace(token))
{
    throw new InvalidOperationException(
        "API login did not return a token.");
}

Log.Information(
    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Token retrieved successfully.");

async Task RefreshTokenAsync(string? rejectedToken = null)
{
    await loginLock.WaitAsync();

    try
    {
        // If the hourly refresh already replaced the rejected token,
        // use the newer token instead of logging in again.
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

async Task RefreshTokenPeriodicallyAsync(CancellationToken cancellationToken)
{
    using var timer = new PeriodicTimer(TimeSpan.FromMinutes(30));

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
        // Normal shutdown.
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Periodic token refresh failed.");
        throw;
    }
}

Task refreshTask =
    RefreshTokenPeriodicallyAsync(refreshCancellation.Token);
try
    { 
  
    // Read eligible Files from SQL Server
    var loadedFiles = await sqlLoader.GetFileid();

    // Filter Heatnsteam files
    var HeatnsteamFiles = loadedFiles
        .Where(x =>
            !string.IsNullOrWhiteSpace(x.ActivityType) &&
            x.ActivityType.Contains(
                "HeatGrid",
                StringComparison.OrdinalIgnoreCase))
        .GroupBy(x => new
        {
            x.FileId,
            x.NodeId,
            x.DataSourceId,
            x.ActivityType,
            x.FileStatus,
            x.FileName,
            x.FromDate,
            x.ToDate,
            x.DateUpdated
        })
        .Select(g => g.First())
        .OrderBy(x => x.FileId)
        .ThenBy(x => x.NodeId)
        .ToList();

    Log.Information(
    "Total Heatnsteam files: {Count}",
    HeatnsteamFiles.Count);

    // Validate FileIds before truncating
    var duplicateFileIds = HeatnsteamFiles
        .GroupBy(x => x.FileId)
        .Where(g => g.Count() > 1)
        .Select(g => g.Key)
        .ToList();

    if (duplicateFileIds.Count > 0)
    {
        throw new InvalidOperationException(
            "Duplicate FileIds found. Review before extraction: " +
            string.Join(", ", duplicateFileIds.Take(20)));
    }

    if (HeatnsteamFiles.Count == 0)
    {
        throw new InvalidOperationException(
           "No eligible Heatnsteam files found. Extraction stopped.");
    }


    // Getting max and mindate from files
    var validDates = HeatnsteamFiles
    .Where(x =>
        DateTime.TryParse(x.FromDate?.ToString(), out _) &&
        DateTime.TryParse(x.ToDate?.ToString(), out _))
    .ToList();

    if (validDates.Count == 0)
    {
        throw new InvalidOperationException(
            "No valid FromDate and ToDate found for Heatnsteam files.");
    }

    DateTime minDate = validDates
        .Min(x => DateTime.Parse(x.FromDate.ToString()!));

    DateTime maxDate = validDates
        .Max(x => DateTime.Parse(x.ToDate.ToString()!));

    Log.Information(
        $"Heatnsteam date range: {minDate:yyyy-MM-dd} to {maxDate:yyyy-MM-dd}");

    Log.Warning("Truncating Heatnsteam destination tables.");

    await sqlLoader.TruncateHeatnsteamTablesAsync();

    Log.Information("Heatnsteam destination tables truncated successfully.");


    const int batchSize = 25;
    const int maxRetries = 3;

    int successCount = 0;
    int failedCount = 0;

    var failedFileIds = new List<int>();

    var failedFileReasons = new Dictionary<int, string>();

    int totalBatches =
    (HeatnsteamFiles.Count + batchSize - 1) / batchSize;

    for (int i = 0; i < HeatnsteamFiles.Count; i += batchSize)
    {
        int batchNumber = i / batchSize + 1;

        var batchFiles = HeatnsteamFiles
            .Skip(i)
            .Take(batchSize)
            .ToList();

        Log.Information(
            $"\n========== BATCH {batchNumber}/{totalBatches} ==========");

        foreach (var file in batchFiles)
        {
            bool success = false;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                string requestToken = Volatile.Read(ref token);
                try
                {
                    if (refreshTask.IsFaulted)
                        await refreshTask;



                    var rows = await apiService.GetInputForFile(
                        requestToken,
                        file.FileId,
                        file.ActivityType);

                    if (rows == null)
                    {
                        throw new InvalidOperationException(
                            $"API returned null for FileId {file.FileId}");
                    }

                    await sqlLoader.InsertHeatnSteamInputs(
                        rows,
                        file.FileId);

                    Log.Information("FileId {FileId}: {Count} records inserted.",file.FileId,rows.Count);

                    successCount++;
                    success = true;
                    break;
                }
                catch (Exception ex)
                {
                    Log.Warning(
                        ex,
                        "FileId {FileId}, attempt {Attempt} failed.",file.FileId, attempt);

                       
                        if (ex.Message.Contains(
                        "Token expired",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        await RefreshTokenAsync(requestToken);
                    }

                    if (attempt < maxRetries)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(5 * attempt));
                    }

                        failedFileReasons[file.FileId] = ex.ToString();
                    }
            }

            if (!success)
            {
                failedFileIds.Add(file.FileId);
                failedCount++;
            }
        }

        Log.Information($"Batch {batchNumber} completed.");
    }

    // =====================================================
    // FINAL SUMMARY
    // =====================================================

    Log.Information("\n========== Heatnsteam INPUT SUMMARY ==========");

    Log.Information($"Total FileIds: {HeatnsteamFiles.Count}");
    Log.Information($"Successful: {successCount}");
    Log.Information($"Failed: {failedCount}");

        if (failedFileIds.Count > 0)
        {
            Log.Warning(
                "Missed FileIds: {FileIds}",
                string.Join(", ", failedFileIds.Distinct()));

            foreach (int missedFileId in failedFileIds.Distinct())
            {
                string reason = failedFileReasons.TryGetValue(
                    missedFileId, out var failureReason)
                    ? failureReason
                    : "Failure reason not recorded.";

                Log.Warning(
                    "Missed FileId {FileId}: Reason: {Reason}",
                    missedFileId,
                    reason);
            }
        }
        else
        {
            Log.Information("All HeatnSteam FileIds processed successfully.");
        }

        Log.Information("HeatnSteam Input Extraction Finished.");


    Log.Information(
    "Waiting 60 seconds before starting Heat Consumption extraction...");

    await Task.Delay(TimeSpan.FromSeconds(60));

    Log.Information(
        "Starting Heatnsteam Consumption extraction...");

        var failedConsumptionYears = new List<int>();
        var failedEmissionYears = new List<int>();


        // Load Heatnsteam Consumption Data


        for (int year = minDate.Year; year <= maxDate.Year; year++)
    {
        if (refreshTask.IsFaulted)
        {
            await refreshTask;
        }

            try
            {
                Log.Information(
                    "Extracting HeatnSteam Consumption for year {Year}...",
                    year);

                string requestToken = Volatile.Read(ref token);
                List<ConsumptionRecord> consumptionRows;

                try
                {
                    consumptionRows = await apiService.GetHeatnsteamConsumption(
                        requestToken,
                        year);
                }
                catch (HttpRequestException ex)
                    when (ex.StatusCode == HttpStatusCode.Unauthorized)
                {
                    Log.Warning(
                        $"Heatnsteam Consumption {year} returned HTTP 401. " +
                        "Refreshing the token and retrying once...");

                    await RefreshTokenAsync(requestToken);

                    consumptionRows = await apiService.GetHeatnsteamConsumption(
                        Volatile.Read(ref token),
                        year);
                }

                Log.Information(
                    $"Heatnsteam Consumption {year}: " +
                    $"{consumptionRows.Count} records extracted.");

                if (consumptionRows.Count > 0)
                {
                    await sqlLoader.InsertHeatConsumption(consumptionRows);

                    Log.Information(
                        $"Heatnsteam Consumption {year}: " +
                        "Database insertion completed.");
                }
                else
                {
                    Log.Information(
                        $"Heatnsteam Consumption {year}: No records returned.");
                }
            }
            catch (Exception ex)
            {
                Log.Error(
                    ex,
                    "HeatnSteam Consumption failed for year {Year}. Error: {Error}",
                    year,
                    ex.Message);
                failedConsumptionYears.Add(year);
            }
        }

    Log.Information("Heatnsteam Consumption Extraction Completed.");



    // Load Heatnsteam Emission Files

    for (int year = minDate.Year; year <= maxDate.Year; year++)
    {

        if (refreshTask.IsFaulted)
        {
            await refreshTask;
        }

            try
            {
                Log.Information(
                    "Extracting HeatnSteam Emission for year {Year}...", year);

                string requestToken = Volatile.Read(ref token);
                List<EmissionRecord> emissionRows;

                try
                {
                    emissionRows = await apiService.GetHeatnsteamEmission(
                        requestToken,
                        year);
                }
                catch (HttpRequestException ex)
                    when (ex.StatusCode == HttpStatusCode.Unauthorized)
                {
                    Log.Warning(
                        $"Heatnsteam Emission {year} returned HTTP 401. " +
                        "Refreshing the token and retrying once...");

                    await RefreshTokenAsync(requestToken);

                    emissionRows = await apiService.GetHeatnsteamEmission(
                        Volatile.Read(ref token),
                        year);
                }

                Log.Information(
                    $"Heatnsteam Emission {year}: " +
                    $"{emissionRows.Count} records extracted.");

                if (emissionRows.Count > 0)
                {
                    await sqlLoader.InsertHeatAndSteamEmissions(emissionRows);

                    Log.Information(
                        $"Heatnsteam Emission {year}: " +
                        "Database insertion completed.");
                }
                else
                {
                    Log.Information(
                        $"Heatnsteam Emission {year}: No records returned.");
                }
            }
            catch (Exception ex)
            {
                Log.Error(
                    ex,
                    "HeatnSteam Emission failed for year {Year}. Error: {Error}",
                    year,
                    ex.Message);

                failedEmissionYears.Add(year);
            }
        }


        Log.Information(
        "========== HeatnSteam EXTRACTION SUMMARY ==========");

        Log.Warning(
            "Failed Consumption Years: {Years}",
            failedConsumptionYears.Count > 0
                ? string.Join(", ", failedConsumptionYears)
                : "None");

        Log.Warning(
            "Failed Emission Years: {Years}",
            failedEmissionYears.Count > 0
                ? string.Join(", ", failedEmissionYears)
                : "None");


        // Final table
        var HeatnsteamFinalService =
        provider.GetRequiredService<FinalTableService>();

    await HeatnsteamFinalService.LoadFinalTable();

    Log.Information("Heatnsteam staging table loaded successfully.");
}
finally
{
    refreshCancellation.Cancel();
    await refreshTask;
}
   
    
}
catch (Exception ex)
{
   Log.Fatal(
        ex,
        "Heatnsteam extraction job terminated due to an unhandled exception.");

    Environment.ExitCode = 1;
}
finally
{
    Log.Information("Heatnsteam extraction job finished.");
    Log.CloseAndFlush();
}
