using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Net;
using System.Text.Json;
using Waste_Extraction.Models;
using Waste_Extraction.Services;
using Serilog;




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
    
    // =====================================================
    // WATER INPUT EXTRACTION - DIRECT SQL
    // =====================================================

    // Read eligible Files from SQL Server
    var loadedFiles = await sqlLoader.GetFileid();

    // Filter Waste files
    var WasteFiles = loadedFiles
        .Where(x =>
            !string.IsNullOrWhiteSpace(x.ActivityType) &&
            x.ActivityType.Contains(
                "Waste",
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

    Log.Information($"Total Waste Files: {WasteFiles.Count}");

    // Validate FileIds before truncating
    var duplicateFileIds = WasteFiles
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

    if (WasteFiles.Count == 0)
    {
        throw new InvalidOperationException(
           "No eligible Waste files found. Extraction stopped.");
    }

    // Getting max and mindate from files
    var validDates = WasteFiles
    .Where(x =>
        DateTime.TryParse(x.FromDate?.ToString(), out _) &&
        DateTime.TryParse(x.ToDate?.ToString(), out _))
    .ToList();

    if (validDates.Count == 0)
    {
        throw new InvalidOperationException(
            "No valid FromDate and ToDate found for Waste files.");
    }

    DateTime minDate = validDates
        .Min(x => DateTime.Parse(x.FromDate.ToString()!));

    DateTime maxDate = validDates
        .Max(x => DateTime.Parse(x.ToDate.ToString()!));

    Log.Information(
        $"Waste date range: {minDate:yyyy-MM-dd} to {maxDate:yyyy-MM-dd}");

    Log.Warning(
    "Truncating Waste destination tables.");

    await sqlLoader.TruncateWasteTablesAsync();

    Log.Information(
        "Waste landing tables truncated successfully.");


    const int batchSize = 25;
    const int maxRetries = 3;

    int successCount = 0;
    int failedCount = 0;

    var failedFileIds = new List<int>();
    var failedFileReasons = new Dictionary<int, string>();



    int totalBatches =
        (WasteFiles.Count + batchSize - 1) / batchSize;

    for (int i = 0; i < WasteFiles.Count; i += batchSize)
    {
        int batchNumber = i / batchSize + 1;

        var batchFiles = WasteFiles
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

                    await sqlLoader.InsertWasteInputs(
                        rows,
                        file.FileId);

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

                    failedFileReasons[file.FileId] = ex.Message;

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

    Log.Information("\n========== Waste INPUT SUMMARY ==========");

    Log.Information($"Total FileIds: {WasteFiles.Count}");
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
        Log.Information(
            "All Waste FileIds processed successfully.");
    }

    Log.Information("Waste Input Extraction Finished.");




    Log.Information(
 "Waiting 60 seconds before starting Waste Consumption extraction...");

    await Task.Delay(TimeSpan.FromSeconds(60));

    Log.Information(
        "Starting Waste Consumption extraction...");


    // Load Waste Consumption Data


    for (int year = minDate.Year; year <= maxDate.Year; year++)
    {
        if (refreshTask.IsFaulted)
        {
            await refreshTask;
        }

        Log.Information(
            $"Extracting Waste Consumption for year {year}...");

        string requestToken = Volatile.Read(ref token);
        List<ConsumptionRecord> consumptionRows;

        try
        {
            consumptionRows = await apiService.GetWasteConsumption(
                requestToken,
                year);
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            Log.Information(
                $"Waste Consumption {year} returned HTTP 401. " +
                "Refreshing the token and retrying once...");

            await RefreshTokenAsync(requestToken);

            consumptionRows = await apiService.GetWasteConsumption(
                Volatile.Read(ref token),
                year);
        }

        Log.Information(
            $"Waste Consumption {year}: " +
            $"{consumptionRows.Count} records extracted.");

        if (consumptionRows.Count > 0)
        {
            await sqlLoader.InsertWasteConsumption(consumptionRows);

            Log.Information(
                $"Waste Consumption {year}: " +
                "Database insertion completed.");
        }
        else
        {
            Log.Information(
                $"Waste Consumption {year}: No records returned.");
        }
    }

    Log.Information("Waste Consumption Extraction Completed.");




    // Load Waste Emission Files

    for (int year = minDate.Year; year <= maxDate.Year; year++)
    {

        if (refreshTask.IsFaulted)
        {
            await refreshTask;
        }

        Log.Information(
            $"Extracting Waste Emission for year {year}...");

        string requestToken = Volatile.Read(ref token);
        List<EmissionRecord> emissionRows;

        try
        {
            emissionRows = await apiService.GetWasteEmission(
                requestToken,
                year);
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            Log.Warning(
                $"Waste Emission {year} returned HTTP 401. " +
                "Refreshing the token and retrying once...");

            await RefreshTokenAsync(requestToken);

            emissionRows = await apiService.GetWasteEmission(
                Volatile.Read(ref token),
                year);
        }

        Log.Information(
            $"Waste Emission {year}: " +
            $"{emissionRows.Count} records extracted.");

        if (emissionRows.Count > 0)
        {
            await sqlLoader.InsertWasteEmissions(emissionRows);

            Log.Information(
                $"Waste Emission {year}: " +
                "Database insertion completed.");
        }
        else
        {
            Log.Information(
                $"Waste Emission {year}: No records returned.");
        }
    }


    // Final table
    var WasteFinalService =
        provider.GetRequiredService<FinalTableService>();

    await WasteFinalService.LoadFinalTable();

    Log.Information("Waste staging table loaded successfully.");
}
catch (Exception ex)
{
    Log.Fatal(ex, "Waste Extraction job terminated due to an unhandled exception.");
    Environment.ExitCode = 1;
}
finally
{
    Log.Information("Waste Extraction job finished.");
    Log.CloseAndFlush();
}