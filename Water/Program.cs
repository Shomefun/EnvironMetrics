using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System.Linq;
using System.Net;
using System.Text.Json;
using Water_extraction.Models;
using Water_extraction.Services;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();
// ---------- Serilog Setup ----------

var runId = $"{DateTime.Now:yyyyMMdd-HHmmss-fff}";

var logPath = Path.Combine(

    "Logs",

    $"Water-extraction-{runId}.log");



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
   Log.Information("Water Extraction job started.");

   var services = new ServiceCollection();
   services.AddTransient<WaterFinalTableService>();
   services.AddSingleton<IConfiguration>(configuration);
   services.AddTransient<ApiService>();
   services.AddTransient<SQLLoaderService>();

   var provider = services.BuildServiceProvider();
   var apiService = provider.GetRequiredService<ApiService>();
   var sqlLoader = provider.GetRequiredService<SQLLoaderService>();

   var loginLock = new SemaphoreSlim(1, 1);
   using var refreshCancellation = new CancellationTokenSource();

   string token = await apiService.Login();
   if (string.IsNullOrWhiteSpace(token))
   {
      throw new InvalidOperationException("API login did not return a token.");
   }
   Log.Information("Token retrieved successfully.");

   async Task RefreshTokenAsync(string? rejectedToken = null)
   {
      await loginLock.WaitAsync();
      try
      {
         // If the hourly refresh already replaced the rejected token, use the newer token instead of logging in again.
         if (rejectedToken != null &&
             Volatile.Read(ref token) != rejectedToken)
         {
            return;
         }
         Log.Information("Refreshing API token...");
         string newToken = await apiService.Login();
         if (string.IsNullOrWhiteSpace(newToken))
         {
            throw new InvalidOperationException("API login did not return a token.");
         }
         Volatile.Write(ref token, newToken);
         Log.Information("API token refreshed.");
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
      catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
      {
         // Normal shutdown.
      }
      catch (Exception ex)
      {
         Log.Error(ex, "Hourly token refresh failed.");
         throw;
      }
   }

   Task refreshTask = RefreshTokenEveryHourAsync(refreshCancellation.Token);

     try
     {      

   // =====================================================
   // WATER INPUT EXTRACTION - DIRECT SQL
   // =====================================================
   var loadedFiles = await sqlLoader.GetWaterFilesAsync();

   var waterFiles = loadedFiles
       .Where(x =>
           !string.IsNullOrWhiteSpace(x.ActivityType) &&
           x.ActivityType.Contains("Water", StringComparison.OrdinalIgnoreCase))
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

   Log.Information("Total Water Files: {Count}", waterFiles.Count);

   var duplicateFileIds = waterFiles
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

   if (waterFiles.Count == 0)
   {
      throw new InvalidOperationException(
          "No eligible Water files found. Extraction stopped.");
   }

        // getting Max and Min year
        var validFromDates = waterFiles
      .Where(x => DateTime.TryParse(x.FromDate, out _))
      .Select(x => DateTime.Parse(x.FromDate!).Year)
      .ToList();

        var validToDates = waterFiles
            .Where(x => DateTime.TryParse(x.ToDate, out _))
            .Select(x => DateTime.Parse(x.ToDate!).Year)
            .ToList();

        if (validFromDates.Count == 0 || validToDates.Count == 0)
        {
            throw new InvalidOperationException(
                "No valid FromDate or ToDate found for Water files.");
        }

        int minYear = validFromDates.Min();
        int maxYear = validToDates.Max();

        Log.Information(
            "Water extraction year range: {MinYear} to {MaxYear}",minYear, maxYear);

        // Truncate Water destination tables once before extraction
        Log.Warning(
            "Truncating Water destination tables before inserting new data.");

        await sqlLoader.TruncateWaterTablesAsync();

        Log.Information(
            "Water destination tables truncated successfully.");

        const int batchSize = 25;
   const int maxRetries = 3;
   int successCount = 0;
   int failedCount = 0;
   var failedFileIds = new List<int>();
   var failedFileReasons = new Dictionary<int, string>();
   int totalBatches = (waterFiles.Count + batchSize - 1) / batchSize;

   for (int i = 0; i < waterFiles.Count; i += batchSize)
   {
      int batchNumber = i / batchSize + 1;
      var batchFiles = waterFiles.Skip(i).Take(batchSize).ToList();

      Log.Information("========== BATCH {BatchNumber}/{TotalBatches} ==========",
          batchNumber, totalBatches);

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
                            requestToken, file.FileId, file.ActivityType);

                        if (rows == null)
                        {
                            throw new InvalidOperationException(
                                $"API returned null for FileId {file.FileId}");
                        }

                        await sqlLoader.InsertWaterInputs(rows, file.FileId);

                        Log.Information(
                            "FileId {FileId}: {Count} records inserted.",
                            file.FileId, rows.Count);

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

                // Only mark as failed after all retries are exhausted.
                if (!success)
                {
                    failedFileIds.Add(file.FileId);
                    failedCount++;

                    Log.Error(
                        "FileId {FileId} failed after {MaxRetries} attempts. Reason: {Reason}",
                        file.FileId,
                        maxRetries,
                        failedFileReasons.TryGetValue(file.FileId, out var reason)
                            ? reason
                            : "Unknown failure");
                }
            }

            Log.Information("Batch {BatchNumber} completed.", batchNumber);
   }

   // =====================================================
   // FINAL SUMMARY
   // =====================================================
   Log.Information("========== WATER INPUT SUMMARY ==========");

   Log.Information("Total FileIds: {Total}", waterFiles.Count);
   Log.Information("Successful: {SuccessCount}", successCount);
   Log.Information("Failed: {FailedCount}", failedCount);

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
                Log.Information("All Water FileIds processed successfully.");
            }

            Log.Information("Water Input Extraction Finished.");

        Log.Information(
"Waiting 60 seconds before starting Water Consumption extraction...");

        await Task.Delay(TimeSpan.FromSeconds(60));

        Log.Information(
            "Starting Water Consumption extraction...");

        var failedConsumptionYears = new List<int>();
        var failedEmissionYears = new List<int>();


        // Load Water Consumption Data
        for (int year = minYear; year <= maxYear; year++)
        {
           if (refreshTask.IsFaulted)
           {
              await refreshTask;
           }


            try
            {
                Log.Information(
                    "Extracting Water Consumption for year {Year}...",
                    year);
                string requestToken = Volatile.Read(ref token);
           List<ConsumptionRecord> consumptionRows;

           try
           {
              consumptionRows = await apiService.GetWaterConsumption(
                  requestToken, year);
           }
           catch (HttpRequestException ex)
               when (ex.StatusCode == HttpStatusCode.Unauthorized)
           {
              Log.Warning(
                  "Water Consumption {Year} returned HTTP 401. " +
                  "Refreshing the token and retrying once...", year);
              await RefreshTokenAsync(requestToken);
              consumptionRows = await apiService.GetWaterConsumption(
                  Volatile.Read(ref token), year);
           }

           Log.Information(
               "Water Consumption {Year}: {Count} records extracted.",
               year, consumptionRows.Count);

           if (consumptionRows.Count > 0)
           {
              await sqlLoader.InsertWaterConsumption(consumptionRows);
              Log.Information(
                  "Water Consumption {Year}: Database insertion completed.", year);
           }
           else
           {
              Log.Information("Water Consumption {Year}: No records returned.", year);
           }
            }
            catch (Exception ex)
            {
                Log.Error(
                    ex,
                    "Water Consumption failed for year {Year}. Error: {Error}",
                    year,
                    ex.Message);
                failedConsumptionYears.Add(year);
            }
        }

        Log.Information("Water Consumption Extraction Completed.");

        // Load Water Emission Files
        for (int year = minYear; year <= maxYear; year++)
        {
           if (refreshTask.IsFaulted)
           {
              await refreshTask;
           }


            try
            {
                Log.Information(
                    "Extracting Water Emission for year {Year}...", year);
                string requestToken = Volatile.Read(ref token);
           List<EmissionRecord> emissionRows;

           try
           {
              emissionRows = await apiService.GetWaterEmission(
                  requestToken, year);
           }
           catch (HttpRequestException ex)
               when (ex.StatusCode == HttpStatusCode.Unauthorized)
           {
              Log.Warning(
                  "Water Emission {Year} returned HTTP 401. " +
                  "Refreshing the token and retrying once...", year);
              await RefreshTokenAsync(requestToken);
              emissionRows = await apiService.GetWaterEmission(
                  Volatile.Read(ref token), year);
           }

           Log.Information(
               "Water Emission {Year}: {Count} records extracted.",
               year, emissionRows.Count);

           if (emissionRows.Count > 0)
           {
              await sqlLoader.InsertWaterEmissions(emissionRows);
              Log.Information(
                  "Water Emission {Year}: Database insertion completed.", year);
           }
           else
           {
              Log.Information("Water Emission {Year}: No records returned.", year);
           }
            }
            catch (Exception ex)
            {
                Log.Error(
                    ex,
                    "Water Emission failed for year {Year}. Error: {Error}",
                    year,
                    ex.Message);
                failedEmissionYears.Add(year);
            }
        }

        Log.Information(
            "========== Water EXTRACTION SUMMARY ==========");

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
        var waterFinalService =
            provider.GetRequiredService<WaterFinalTableService>();
        await waterFinalService.LoadFinalTable();
        Log.Information("WATER_DATA loaded successfully.");
     }
     finally
     {
        refreshCancellation.Cancel();
        await refreshTask;
     }

     Log.Information("Water Extraction job completed successfully.");
}
catch (Exception ex)
{
   Log.Fatal(ex, "Water Extraction job terminated due to an unhandled exception.");
   Environment.ExitCode = 1;
}
finally
{
   Log.Information("Water Extraction job finished.");
   Log.CloseAndFlush();
}