using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Water_extraction.Models;


namespace Water_extraction.Services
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
                $"{baseUrl}/Auth/Login?tenantName={tenantName}";

            var requestBody = new
            {
                username,
                password
            };

            var content =
                new StringContent(
                    JsonSerializer.Serialize(requestBody),
                    Encoding.UTF8,
                    "application/json");

            HttpResponseMessage response =
                await _httpClient.PostAsync(url, content);

           

          

            string responseJson =
                await response.Content.ReadAsStringAsync();

            var loginResponse =
                JsonSerializer.Deserialize<LoginResponse>(
                    responseJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            if (loginResponse == null)
                throw new Exception("Login response is empty.");

            if (!loginResponse.IsLoggedIn)
                throw new Exception(loginResponse.ErrorMessage);

            return loginResponse.JwtToken;
        }

        // Nodes
        public async Task<List<Node>> GetAllNodes(string token)
        {
            List<Node> allNodes = new();

            int page = 1;
            int totalPages = 1;

            while (page <= totalPages)
            {
                var result = await GetNodesPage(token, page);

                allNodes.AddRange(result.Nodes);

                totalPages = result.TotalPages;

                Console.WriteLine($"Retrieved Page {page} of {totalPages}");

                page++;
            }

            return allNodes;
        }

        // Datsources
        public async Task<List<DataSource>> GetAllDatasources(string token)
        {
            List<DataSource> allDatasources = new();

            int page = 1;
            int totalPages = 1;

            while (page <= totalPages)
            {
                var result =
                    await GetDatasourcesPage(token, page);

                allDatasources.AddRange(result.DataSources);

                totalPages = result.TotalPages;

                page++;
            }

            return allDatasources;
        }

        private async Task<(List<DataSource> DataSources, int TotalPages)>
    GetDatasourcesPage(string token, int page)
        {
            string url =
                "https://secure1.greenstoneplus.com/APIGateway/datasources";

            _httpClient.DefaultRequestHeaders.Clear();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token);

            var requestBody = new
            {
                responseType = "Lightweight",
                pagination = new
                {
                    page = page,
                    pageSize = 500,
                    sortBy = "nodeName",
                    sortOrder = "asc"
                }
            };

            var content =
                new StringContent(
                    JsonSerializer.Serialize(requestBody),
                    Encoding.UTF8,
                    "application/json");

            var response =
                await _httpClient.PostAsync(url, content);

            response.EnsureSuccessStatusCode();

            string json =
                await response.Content.ReadAsStringAsync();

            var result =
                JsonSerializer.Deserialize<DatasourcesResponse>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return
            (
                result?.Data?.Data ??
                    new List<DataSource>(),

                result?.Data?.Pagination?.TotalPages ?? 1
            );
        }

        private async Task<(List<Node> Nodes, int TotalPages)>
            GetNodesPage(string token, int page)
        {
            string url =
                "https://secure1.greenstoneplus.com/APIGateway/nodes";

            _httpClient.DefaultRequestHeaders.Clear();

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer",
                    token);

            var requestBody = new
            {
                responseType = "Lightweight",
                pagination = new
                {
                    page = page,
                    pageSize = 500,
                    sortBy = "nodeName",
                    sortOrder = "asc",
                    filters = Array.Empty<object>()
                }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            var response =
                await _httpClient.PostAsync(url, content);

            response.EnsureSuccessStatusCode();

            var json =
                await response.Content.ReadAsStringAsync();

            var result =
                JsonSerializer.Deserialize<NodesResponse>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return
            (
                result?.Data?.Data ?? new List<Node>(),
                result?.Data?.Pagination?.TotalPages ?? 1
            );
        }


        //Files
        public async Task<List<FileRecord>> GetFilesForNode(
    int nodeId,
    Func<Task<string>> getToken,
    Func<string, Task> refreshRejectedToken)
        {
            var allFiles = new List<FileRecord>();

            int page = 1;
            const int pageSize = 500;

            while (true)
            {
                var pageData = await GetFilesPage(
                    nodeId,
                    page,
                    pageSize,
                    getToken,
                    refreshRejectedToken);

                allFiles.AddRange(pageData);

                Console.WriteLine(
                    $"Node {nodeId} - Page {page} - " +
                    $"Records {pageData.Count} - " +
                    $"Total so far {allFiles.Count}");

                // Assumes the API returns a full page whenever more
                // records are available.
                if (pageData.Count < pageSize)
                {
                    break;
                }

                page++;
            }

            return allFiles;
        }

        private async Task<List<FileRecord>> GetFilesPage(
            int nodeId,
            int page,
            int pageSize,
            Func<Task<string>> getToken,
            Func<string, Task> refreshRejectedToken)
        {
            const string url =
                "https://secure1.greenstoneplus.com/APIGateway/EnvironmentInput/files";

            var requestBody = new
            {
                viewId = 3,
                nodeId = nodeId,
                includeHierarchy = true,
                pagination = new
                {
                    page = page,
                    pageSize = pageSize
                }
            };

            string requestJson = JsonSerializer.Serialize(requestBody);

            const int maxRateLimitResponses = 5;
            int rateLimitResponses = 0;
            bool retriedUnauthorized = false;

            while (true)
            {
                // Read the current token for every attempt.
                string requestToken = await getToken();

                using var request = new HttpRequestMessage(HttpMethod.Post, url);

                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", requestToken);

                request.Content = new StringContent(
                    requestJson,
                    Encoding.UTF8,
                    "application/json");

                using var response = await _httpClient.SendAsync(request);

                if (response.StatusCode == HttpStatusCode.Unauthorized &&
                    !retriedUnauthorized)
                {
                    retriedUnauthorized = true;

                    Console.WriteLine(
                        $"Node {nodeId}, page {page}: HTTP 401. " +
                        "Refreshing token and retrying once.");

                    await refreshRejectedToken(requestToken);
                    continue;
                }

                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    rateLimitResponses++;

                    if (rateLimitResponses >= maxRateLimitResponses)
                    {
                        throw new HttpRequestException(
                            $"Node {nodeId}, page {page}: API returned HTTP 429 " +
                            $"{rateLimitResponses} times. Extraction stopped.",
                            null,
                            response.StatusCode);
                    }

                    // Use Retry-After when supplied; otherwise wait 10 seconds.
                    TimeSpan delay = TimeSpan.FromSeconds(10);
                    var retryAfter = response.Headers.RetryAfter;

                    if (retryAfter?.Delta is TimeSpan delta)
                    {
                        delay = delta;
                    }
                    else if (retryAfter?.Date is DateTimeOffset retryDate)
                    {
                        delay = retryDate - DateTimeOffset.UtcNow;
                    }

                    if (delay < TimeSpan.Zero)
                    {
                        delay = TimeSpan.Zero;
                    }

                    Console.WriteLine(
                        $"Node {nodeId}, page {page}: HTTP 429. " +
                        $"Waiting {delay.TotalSeconds:F0} seconds before retry.");

                    await Task.Delay(delay);
                    continue;
                }

                string json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException(
                        $"Node {nodeId}, page {page}: " +
                        $"HTTP {(int)response.StatusCode}. Response: {json}",
                        null,
                        response.StatusCode);
                }

                var result = JsonSerializer.Deserialize<FilesResponse>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (result?.Data?.Data == null)
                {
                    throw new InvalidOperationException(
                        $"Node {nodeId}, page {page}: " +
                        "API response did not contain the files list.");
                }

                return result.Data.Data;
            }
        }

        //Inputfiles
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

                // Refresh token after every full batch
                token = await Login();

                page++;
            }

            return allRows;
        }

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

            string jsonBody = JsonSerializer.Serialize(requestBody);

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    using var request = new HttpRequestMessage(
                        HttpMethod.Post,
                        url);

                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);

                    request.Content = new StringContent(
                        jsonBody,
                        Encoding.UTF8,
                        "application/json");

                    using var response =
                        await _httpClient.SendAsync(request);

                    if (response.StatusCode ==
                        System.Net.HttpStatusCode.Unauthorized)
                    {
                        throw new HttpRequestException(
                            $"Token expired for FileId {fileId}",
                            null,
                            response.StatusCode);
                    }

                    if (response.StatusCode ==
                        System.Net.HttpStatusCode.TooManyRequests ||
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
                          System.Net.HttpStatusCode.Unauthorized)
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
        //consumption

        public async Task<List<ConsumptionRecord>>GetWaterConsumption(string token,int year)
        {
            string url =
                "https://secure1.greenstoneplus.com/APIGateway/ExportConsumptionData/Water";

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

            var response =
                await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                string errorText = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"Year {year} failed");
                Console.WriteLine(errorText);

                return new List<ConsumptionRecord>();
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

                Console.WriteLine(
                    $"Active Rows : {result.Data.ActiveData.Count}");
            }

            if (result?.Data?.ModelledData != null)
            {
                foreach (var row in result.Data.ModelledData)
                {
                    row.DataType = "Modelled";
                    rows.Add(row);
                }

                Console.WriteLine(
                    $"Modelled Rows : {result.Data.ModelledData.Count}");
            }
            Console.WriteLine(
               $"Water Year {year}: {rows.Count} records");

            return rows;
        }

        //emission
        public async Task<List<EmissionRecord>>
    GetWaterEmission(
        string token,
        int year)
        {
            string url =
                "https://secure1.greenstoneplus.com/APIGateway/ExportEmissionData/Water";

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

            var response =
                await _httpClient.PostAsync(
                    url,
                    content);

            if (!response.IsSuccessStatusCode)
            {
                string errorText =
                    await response.Content.ReadAsStringAsync();

                Console.WriteLine(errorText);

                throw new Exception(errorText);
            }

            string json =
                await response.Content.ReadAsStringAsync();

            var result =
                JsonSerializer.Deserialize<EmissionResponse>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            List<EmissionRecord> rows = new();

            if (result?.Data?.ActiveData != null)
            {
                foreach (var row in result.Data.ActiveData)
                {
                    row.DataType = "Active";
                    rows.Add(row);
                }

                Console.WriteLine(
                    $"Active Emission Rows : {result.Data.ActiveData.Count}");
            }

            if (result?.Data?.ModelledData != null)
            {
                foreach (var row in result.Data.ModelledData)
                {
                    row.DataType = "Modelled";
                    rows.Add(row);
                }

                Console.WriteLine(
                    $"Modelled Emission Rows : {result.Data.ModelledData.Count}");
            }

            return rows;
        }
    }
}