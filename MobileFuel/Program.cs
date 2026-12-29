using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MobileFuel_extraction.Models;
using MobileFuel_extraction.Services;
using Serilog;
using System.Linq;
using System.Net;
using System.Text.Json;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

// ---------- Serilog Setup ----------
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

AppDomain.CurrentDomain.UnhandledException += (_, e) =>
    Log.Fatal(e.ExceptionObject as Exception, "Unhandled exception terminated the process.");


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

async Task RefreshTokenEveryHourAsync(CancellationToken cancellationToken)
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
        Log.Error(ex, "Hourly token refresh failed.");
        throw;
    }
}

Task refreshTask =
    RefreshTokenEveryHourAsync(refreshCancellation.Token);
try
{
    // Truncate all tables before inserting
    //await sqlLoader.TruncateMobileFuelTablesAsync();

    // Read NodeIds directly from Master_Nodes table
    var nodeIds = await sqlLoader.GetNodeIdsAsync();

    if (nodeIds.Count == 0)
    {
        throw new InvalidOperationException(
            "Master_Nodes table did not contain any NodeIds.");
    }

    Log.Information(
        $"NodeIds loaded from SQL: {nodeIds.Count}");



    // =====================================================
    // WATER INPUT EXTRACTION - DIRECT SQL
    // =====================================================

    // Read eligible Files from SQL Server
    var loadedFiles = await sqlLoader.GetFileid();

    // Filter MobileFuel files
    var MobileFuelFiles = loadedFiles
        .Where(x =>
            !string.IsNullOrWhiteSpace(x.ActivityType) &&
            x.ActivityType.Contains(
                "RoadBusiness",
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

    Log.Information($"Total MobileFuel Files: {MobileFuelFiles.Count}");

    // Validate FileIds before truncating
    var duplicateFileIds = MobileFuelFiles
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

    if (MobileFuelFiles.Count == 0)
    {
        throw new InvalidOperationException(
           "No eligible MobileFuel files found. Extraction stopped.");
    }

    // Getting max and mindate from files
    var validDates = MobileFuelFiles
    .Where(x =>
        DateTime.TryParse(x.FromDate?.ToString(), out _) &&
        DateTime.TryParse(x.ToDate?.ToString(), out _))
    .ToList();

    if (validDates.Count == 0)
    {
        throw new InvalidOperationException(
            "No valid FromDate and ToDate found for MobileFuel files.");
    }

    DateTime minDate = validDates
        .Min(x => DateTime.Parse(x.FromDate.ToString()!));

    DateTime maxDate = validDates
        .Max(x => DateTime.Parse(x.ToDate.ToString()!));
 
    Log.Information(
        $"MobileFuel date range: {minDate:yyyy-MM-dd} to {maxDate:yyyy-MM-dd}");

    const int batchSize = 25;
    const int maxRetries = 3;

    int successCount = 0;
    int failedCount = 0;

    var failedFileIds = new List<int>();

    int totalBatches =
        (MobileFuelFiles.Count + batchSize - 1) / batchSize;

    for (int i = 0; i < MobileFuelFiles.Count; i += batchSize)
    {
        int batchNumber = i / batchSize + 1;

        var batchFiles = MobileFuelFiles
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

                    await sqlLoader.InsertMobileFuelInputs( rows, file.FileId);

                    Log.Information(
                        $"FileId {file.FileId}: {rows.Count} records inserted.");

                    successCount++;
                    success = true;
                    break;
                }
                catch (Exception ex)
                {
                    Log.Warning(ex,
                   "FileId {FileId}, attempt {Attempt} failed.",
                   file.FileId, attempt);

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

    Log.Information("\n========== MobileFuel INPUT SUMMARY ==========");

    Log.Information($"Total FileIds: {MobileFuelFiles.Count}");
    Log.Information($"Successful: {successCount}");
    Log.Information($"Failed: {failedCount}");

    if (failedFileIds.Count > 0)
    {
        Log.Warning("Missed FileIds: {FileIds}",
            string.Join(", ", failedFileIds.Distinct()));
    }
    else
    {
        Log.Information("All MobileFuel FileIds processed successfully.");
    }

    Log.Information("MobileFuel Input Extraction Finished.");

    

    Log.Information(
 "Waiting 60 seconds before starting MobileFuel Consumption extraction...");
    
    await Task.Delay(TimeSpan.FromSeconds(60));
    
    Log.Information(
        "Starting MobileFuel Consumption extraction...");
 
    // Load MobileFuel Consumption Data


    for (int year = minDate.Year; year <= maxDate.Year; year++)
    {
        if (refreshTask.IsFaulted)
        {
            await refreshTask;
        }

        Log.Information(
            $"Extracting MobileFuel Consumption for year {year}...");

        string requestToken = Volatile.Read(ref token);
        List<ConsumptionRecord> consumptionRows;

        try
        {
            consumptionRows = await apiService.GetMobileFuelConsumption(
                requestToken,
                year);
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            Log.Information(
                $"MobileFuel Consumption {year} returned HTTP 401. " +
                "Refreshing the token and retrying once...");

            await RefreshTokenAsync(requestToken);

            consumptionRows = await apiService.GetMobileFuelConsumption(
                Volatile.Read(ref token),
                year);
        }

        Log.Information(
            $"MobileFuel Consumption {year}: " +
            $"{consumptionRows.Count} records extracted.");

        if (consumptionRows.Count > 0)
        {
            await sqlLoader.InsertMobileFuelConsumption(consumptionRows);

            Log.Information(
                $"MobileFuel Consumption {year}: " +
                "Database insertion completed.");
        }
        else
        {
            Log.Information(
                $"MobileFuel Consumption {year}: No records returned.");
        }
    }

    Log.Information("MobileFuel Consumption Extraction Completed.");


    // Load MobileFuel Emission Files

    for (int year = minDate.Year; year <= maxDate.Year; year++)
    {

        if (refreshTask.IsFaulted)
        {
            await refreshTask;
        }

        Log.Information(
            $"Extracting MobileFuel Emission for year {year}...");

        string requestToken = Volatile.Read(ref token);
        List<EmissionRecord> emissionRows;

        try
        {
            emissionRows = await apiService.GetMobileFuelEmission(
                requestToken,
                year);
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            Log.Warning(
                $"MobileFuel Emission {year} returned HTTP 401. " +
                "Refreshing the token and retrying once...");

            await RefreshTokenAsync(requestToken);

            emissionRows = await apiService.GetMobileFuelEmission(
                Volatile.Read(ref token),
                year);
        }

        Log.Information(
            $"MobileFuel Emission {year}: " +
            $"{emissionRows.Count} records extracted.");

        if (emissionRows.Count > 0)
        {
            await sqlLoader.InsertMobileFuelEmissions(emissionRows);

            Log.Information(
                $"MobileFuel Emission {year}: " +
                "Database insertion completed.");
        }
        else
        {
            Log.Information(
                $"MobileFuel Emission {year}: No records returned.");
        }
    }


    // Final table
    var MobileFuelFinalService =
        provider.GetRequiredService<FinalTableService>();

    await MobileFuelFinalService.LoadFinalTable();

    Log.Information("MobileFuel staging table loaded successfully.");
}
catch (Exception ex)
{
    Log.Fatal(ex, "MobileFuel Extraction job terminated due to an unhandled exception.");
    Environment.ExitCode = 1;
}
finally
{
    Log.Information("MobileFuel Extraction job finished.");
    Log.CloseAndFlush();
}