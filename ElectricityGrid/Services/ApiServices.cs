using Electricity_grid_extraction.Models;
using Microsoft.Extensions.Configuration;
using System.Data.Common;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Serilog;


namespace Electricity_grid_extraction.Services
{
    public class ApiService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public ApiService(IConfiguration configuration)
        {
            _configuration = configuration;

            _httpClient = new HttpClient();

            _httpClient.Timeout =
                TimeSpan.FromMinutes(5);
        }

        public async Task<string> Login()
        {
            string baseUrl =
                _configuration["ApiSettings:BaseUrl"]!;

            string tenantName =
                _configuration["ApiSettings:TenantName"]!;

            string username =
                _configuration["ApiSettings:Username"]!;

            string password =
                _configuration["ApiSettings:Password"]!;

            string url =
               $"{baseUrl}/Auth/Login?tenantName={Uri.EscapeDataString(tenantName)}";

            const int maxRetries = 5;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    var requestBody = new
                    {
                        username,
                        password
                    };

                    using var content = new StringContent(
                        JsonSerializer.Serialize(requestBody),
                        Encoding.UTF8,
                        "application/json");

                    using var response =
                        await _httpClient.PostAsync(url, content);

                    string responseJson =
                        await response.Content.ReadAsStringAsync();

                    // Handle API throttling and temporary server errors
                    if (response.StatusCode ==
                            System.Net.HttpStatusCode.TooManyRequests ||
                        (int)response.StatusCode >= 500)
                    {
                        if (attempt == maxRetries)
                        {
                            throw new HttpRequestException(
                                $"Login failed after {maxRetries} attempts. " +
                                $"HTTP {(int)response.StatusCode}",
                                null,
                                response.StatusCode);
                        }

                        TimeSpan delay =
                            response.Headers.RetryAfter?.Delta
                            ?? TimeSpan.FromSeconds(
                                Math.Min(60, 5 * Math.Pow(2, attempt - 1)));

                        if (delay < TimeSpan.Zero)
                            delay = TimeSpan.FromSeconds(5);

                        if (response.Headers.RetryAfter?.Date is DateTimeOffset retryDate)
                        {
                            delay = retryDate - DateTimeOffset.UtcNow;

                            if (delay < TimeSpan.Zero)
                                delay = TimeSpan.Zero;
                        }

                        Log.Information(
                            $"Login HTTP {(int)response.StatusCode}. " +
                            $"Retrying in {delay.TotalSeconds:F0} seconds...");

                        await Task.Delay(delay);
                        continue;
                    }

                    // Do not deserialize unsuccessful HTTP responses
                    response.EnsureSuccessStatusCode();

                    LoginResponse? loginResponse;

                    try
                    {
                        loginResponse =
                            JsonSerializer.Deserialize<LoginResponse>(
                                responseJson,
                                new JsonSerializerOptions
                                {
                                    PropertyNameCaseInsensitive = true
                                });
                    }
                    catch (JsonException ex)
                    {
                        // Avoid printing response bodies that may contain credentials
                        throw new InvalidOperationException(
                            "Login API returned invalid JSON. " +
                            $"HTTP {(int)response.StatusCode}. " +
                            $"Content-Type: {response.Content.Headers.ContentType}",
                            ex);
                    }

                    if (loginResponse == null)
                    {
                        throw new InvalidOperationException(
                            "Login response is empty.");
                    }

                    if (!loginResponse.IsLoggedIn)
                    {
                        throw new InvalidOperationException(
                            "Login was rejected by the API: " +
                            loginResponse.ErrorMessage);
                    }

                    if (string.IsNullOrWhiteSpace(loginResponse.JwtToken))
                    {
                        throw new InvalidOperationException(
                            "Login succeeded but JWT token is missing.");
                    }

                    Log.Information("Login successful");

                    return loginResponse.JwtToken;
                }
                catch (HttpRequestException ex)
                    when (!ex.StatusCode.HasValue && attempt < maxRetries)
                {
                    int delay = Math.Min(60, 5 * (1 << (attempt - 1)));

                    Log.Information(
                        $"Login connection error. Retrying in {delay} seconds...");

                    await Task.Delay(TimeSpan.FromSeconds(delay));
                }
                catch (TaskCanceledException)
                    when (attempt < maxRetries)
                {
                    int delay = Math.Min(60, 5 * (1 << (attempt - 1)));

                    Log.Information(
                        $"Login timeout. Retrying in {delay} seconds...");

                    await Task.Delay(TimeSpan.FromSeconds(delay));
                }
            }

            throw new Exception("Login failed after maximum retries.");
        }



        // =====================================================
        // GET ALL INPUT RECORDS FOR A FILEID
        // =====================================================

        public async Task<List<InputRecord>> GetInputForFile(
            string token,
            int fileId,
            string activityType)
        {
            List<InputRecord> allRows = new();

            int page = 1;
            const int pageSize = 25;

            while (true)
            {
                var pageRows = await GetInputPage(
                    token,
                    fileId,
                    activityType,
                    page);

                allRows.AddRange(pageRows);

                Console.WriteLine(
                    $"FileId {fileId} | Page {page} | Rows {pageRows.Count}");

                if (pageRows.Count < pageSize)
                {
                    break;
                }


                page++;
            }

            return allRows;
        }

        // =====================================================
        // GET INPUT PAGE
        // =====================================================

        private async Task<List<InputRecord>> GetInputPage(
            string token,
            int fileId,
            string activityType,
            int page)
        {
            const string url =
                "https://secure1.greenstoneplus.com/APIGateway/EnvironmentInput/get";

            const int maxRetries = 5;

            var requestBody = new
            {
                fileId,
                activityType,
                pagination = new
                {
                    page,
                    pageSize = 25
                }
            };

            string jsonBody =
                JsonSerializer.Serialize(requestBody);

            for (int attempt = 1;
                 attempt <= maxRetries;
                 attempt++)
            {
                try
                {
                    using var request = new HttpRequestMessage(
                        HttpMethod.Post,
                        url);

                    request.Headers.Authorization =
                        new AuthenticationHeaderValue(
                            "Bearer",
                            token);

                    request.Content = new StringContent(
                        jsonBody,
                        Encoding.UTF8,
                        "application/json");

                    using var response =
                        await _httpClient.SendAsync(request);

                    if (response.StatusCode ==
                        HttpStatusCode.Unauthorized)
                    {
                        throw new HttpRequestException(
                            $"Token expired for FileId {fileId}",
                            null,
                            response.StatusCode);
                    }

                    if (response.StatusCode ==
                        HttpStatusCode.TooManyRequests ||
                        (int)response.StatusCode >= 500)
                    {
                        if (attempt < maxRetries)
                        {
                            await Task.Delay(
                                TimeSpan.FromSeconds(
                                    Math.Min(60, 5 * attempt)));

                            continue;
                        }
                    }

                    response.EnsureSuccessStatusCode();

                    string json =
                        await response.Content.ReadAsStringAsync();

                    var result =
                        JsonSerializer.Deserialize<InputResponse>(
                            json,
                            new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });

                    if (result?.Data?.PagedInputFiles?.Data == null)
                    {
                        throw new InvalidOperationException(
                            $"Invalid response for FileId {fileId}, Page {page}");
                    }

                    return result.Data.PagedInputFiles.Data;
                }
                catch (HttpRequestException ex)
                    when (ex.StatusCode ==
                          HttpStatusCode.Unauthorized)
                {
                    throw;
                }
                catch (Exception ex)
                    when (ex is HttpRequestException ||
                          ex is TaskCanceledException)
                {
                    if (attempt == maxRetries)
                        throw;

                    Console.WriteLine(
                        $"Retry {attempt} | FileId {fileId} | " +
                        $"Page {page}: {ex.Message}");

                    await Task.Delay(
                        TimeSpan.FromSeconds(
                            Math.Min(60, 5 * attempt)));
                }
            }

            throw new Exception(
                $"Failed FileId {fileId}, Page {page}");
        }


        //    //consumption

        public async Task<List<ConsumptionRecord>> GetElectricityGridConsumptionData(
      string token,
      int year)
        {
            string url =
                "https://secure1.greenstoneplus.com/APIGateway/ExportConsumptionData/ElectricityGrid";

            _httpClient.DefaultRequestHeaders.Clear();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var requestBody = new
            {
                viewName = "Abbott Company View",

                nodeReference = "root",

                fromDate = $"{year}-01-01",

                toDate = $"{year}-12-31",

                includeHierarchy = true,

                scope = new[]
                {
            "Scope 1",
            "Scope 2",
            "Scope 3"
        }
            };

            var content =
                new StringContent(
                    JsonSerializer.Serialize(requestBody),
                    Encoding.UTF8,
                    "application/json");

            using var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                Log.Error(
                    "Electricity Grid consumption API failed for year {Year}. HTTP {StatusCode}",
                    year,
                    (int)response.StatusCode);

                response.EnsureSuccessStatusCode();
            }

            string json =
                await response.Content.ReadAsStringAsync();

         
            

            var result =
                JsonSerializer.Deserialize<ConsumptionResponse>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            List<ConsumptionRecord> rows = new();

            if (result?.Data?.ActiveData != null)
            {
                foreach (var row in result.Data.ActiveData)
                {
                    row.DataType = "Active";
                    rows.Add(row);
                }
            }

         

            Console.WriteLine(
                $"ElectricityGrid Consumption Year {year} : {rows.Count} records");

            return rows;
        }

        
        // emission
        public async Task<List<EmissionRecord>> GetElectricityEmission(
            string token,
            int year)
        {
            string url =
                "https://secure1.greenstoneplus.com/APIGateway/ExportEmissionData/ElectricityGrid";

            _httpClient.DefaultRequestHeaders.Clear();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token);

            var requestBody = new
            {
                viewName = "Abbott Company View",

                nodeReference = "root",

                fromDate = $"{year}-01-01",

                toDate = $"{year}-12-31",

                includeHierarchy = true,

                scope = new[]
                {
            "Scope 1",
            "Scope 2",
            "Scope 3"
        }
            };

            var content =
                new StringContent(
                    JsonSerializer.Serialize(requestBody),
                    Encoding.UTF8,
                    "application/json");

            using var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                Log.Error(
                    "Electricity Grid Emission API failed for year {Year}. HTTP {StatusCode}",
                    year,
                    (int)response.StatusCode);

                response.EnsureSuccessStatusCode();
            }
            string json =
                await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            options.Converters.Add(new NullableDecimalConverter());

            var result = JsonSerializer.Deserialize<EmissionResponse>(
                json,
                options);

            List<EmissionRecord> rows = new();

            if (result?.Data?.ActiveData != null)
            {
                foreach (var row in result.Data.ActiveData)
                {
                    row.DataType = "Active";
                    rows.Add(row);
                }
            }
 

            Console.WriteLine(
                $"Electricity Emission Year {year} : {rows.Count} records");

            return rows;
        }

             
    }

    public class NullableDecimalConverter : System.Text.Json.Serialization.JsonConverter<decimal?>
    {
        public override decimal? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            if (reader.TokenType == JsonTokenType.Number)
                return reader.GetDecimal();

            if (reader.TokenType == JsonTokenType.String)
            {
                string? value = reader.GetString();

                if (string.IsNullOrWhiteSpace(value))
                    return null;

                if (decimal.TryParse(
                    value,
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal result))
                {
                    return result;
                }
            }

            throw new JsonException(
    $"Invalid decimal value. TokenType: {reader.TokenType}, " +
    $"Value: {(reader.TokenType == JsonTokenType.String ? reader.GetString() : "Non-string value")}, " +
    $"Position: {reader.TokenStartIndex}");
        }

        public override void Write(
            Utf8JsonWriter writer,
            decimal? value,
            JsonSerializerOptions options)
        {
            if (value.HasValue)
                writer.WriteNumberValue(value.Value);
            else
                writer.WriteNullValue();
        }
    }
}