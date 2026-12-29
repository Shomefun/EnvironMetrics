using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Master_Table_Extraction.Models;
using Serilog;


namespace Master_Table_Extraction.Services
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

                Log.Information("Nodes extracted: Page {Page} of {TotalPages}.",page, totalPages);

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

                Log.Information("Datasources extracted: Page {Page} of {TotalPages}.",page, totalPages);

               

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
                responseType = "Full",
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

            string json_output =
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

                Log.Information("Node {NodeId}: Page {Page}, Records {RecordCount}, Total retrieved {TotalCount}.",
                                 nodeId, page, pageData.Count, allFiles.Count);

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

                    Log.Warning("Node {NodeId}, Page {Page}: HTTP 401 Unauthorized. Refreshing token and retrying once.",
                                nodeId, page);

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

                    Log.Warning("Node {NodeId}, Page {Page}: HTTP 429 Too Many Requests. Waiting {DelaySeconds:F0} seconds before retry.",
                                 nodeId, page, delay.TotalSeconds);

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

       
       
    }
}