using Non_electricity_extraction.Models;
using Microsoft.Extensions.Configuration;
using Serilog;
using System.Data.Common;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;



namespace Non_electricity_extraction.Services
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
        //    public async Task<List<Node>> GetAllNodes(string token)
        //    {
        //        List<Node> allNodes = new();

        //        int page = 1;
        //        int totalPages = 1;

        //        while (page <= totalPages)
        //        {
        //            var result = await GetNodesPage(token, page);

        //            allNodes.AddRange(result.Nodes);

        //            totalPages = result.TotalPages;

        //            Console.WriteLine($"Retrieved Page {page} of {totalPages}");

        //            page++;
        //        }

        //        return allNodes;
        //    }

        //    // Datsources
        //    public async Task<List<DataSource>> GetAllDatasources(string token)
        //    {
        //        List<DataSource> allDatasources = new();

        //        int page = 1;
        //        int totalPages = 1;

        //        while (page <= totalPages)
        //        {
        //            var result =
        //                await GetDatasourcesPage(token, page);

        //            allDatasources.AddRange(result.DataSources);

        //            totalPages = result.TotalPages;

        //            //Console.WriteLine(
        //            //    $"Datasource Page {page} of {totalPages}");

        //            page++;
        //        }

        //        return allDatasources;
        //    }

        //    private async Task<(List<DataSource> DataSources, int TotalPages)>
        //GetDatasourcesPage(string token, int page)
        //    {
        //        string url =
        //            "https://secure1.greenstoneplus.com/APIGateway/datasources";

        //        _httpClient.DefaultRequestHeaders.Clear();

        //        _httpClient.DefaultRequestHeaders.Authorization =
        //            new AuthenticationHeaderValue(
        //                "Bearer",
        //                token);

        //        var requestBody = new
        //        {
        //            responseType = "Lightweight",
        //            pagination = new
        //            {
        //                page = page,
        //                pageSize = 500,
        //                sortBy = "nodeName",
        //                sortOrder = "asc"
        //            }
        //        };

        //        var content =
        //            new StringContent(
        //                JsonSerializer.Serialize(requestBody),
        //                Encoding.UTF8,
        //                "application/json");

        //        var response =
        //            await _httpClient.PostAsync(url, content);

        //        response.EnsureSuccessStatusCode();

        //        string json =
        //            await response.Content.ReadAsStringAsync();

        //        var result =
        //            JsonSerializer.Deserialize<DatasourcesResponse>(
        //                json,
        //                new JsonSerializerOptions
        //                {
        //                    PropertyNameCaseInsensitive = true
        //                });

        //        return
        //        (
        //            result?.Data?.Data ??
        //                new List<DataSource>(),

        //            result?.Data?.Pagination?.TotalPages ?? 1
        //        );
        //    }

        //    private async Task<(List<Node> Nodes, int TotalPages)>
        //        GetNodesPage(string token, int page)
        //    {
        //        string url =
        //            "https://secure1.greenstoneplus.com/APIGateway/nodes";

        //        _httpClient.DefaultRequestHeaders.Clear();

        //        _httpClient.DefaultRequestHeaders.Authorization =
        //            new System.Net.Http.Headers.AuthenticationHeaderValue(
        //                "Bearer",
        //                token);

        //        var requestBody = new
        //        {
        //            responseType = "Lightweight",
        //            pagination = new
        //            {
        //                page = page,
        //                pageSize = 500,
        //                sortBy = "nodeName",
        //                sortOrder = "asc",
        //                filters = Array.Empty<object>()
        //            }
        //        };

        //        var content = new StringContent(
        //            JsonSerializer.Serialize(requestBody),
        //            Encoding.UTF8,
        //            "application/json");

        //        var response =
        //            await _httpClient.PostAsync(url, content);

        //        response.EnsureSuccessStatusCode();

        //        var json =
        //            await response.Content.ReadAsStringAsync();

        //        var result =
        //            JsonSerializer.Deserialize<NodesResponse>(
        //                json,
        //                new JsonSerializerOptions
        //                {
        //                    PropertyNameCaseInsensitive = true
        //                });

        //        return
        //        (
        //            result?.Data?.Data ?? new List<Node>(),
        //            result?.Data?.Pagination?.TotalPages ?? 1
        //        );
        //    }


        //Files
        public async Task<List<FileRecord>> GetFilesForNode(
    string token,
    int nodeId)
        {
            List<FileRecord> allFiles = new();

            int page = 1;
            bool hasMoreRecords = true;

            while (hasMoreRecords)
            {
                var pageData =
                    await GetFilesPage(
                        token,
                        nodeId,
                        page);

                allFiles.AddRange(pageData);

                Log.Information(
                    $"Node {nodeId} - Page {page} - Records {pageData.Count}");

                hasMoreRecords =
                    pageData.Count == 500;

                page++;
            }

            return allFiles;
        }

        private async Task<List<FileRecord>>
    GetFilesPage(
        string token,
        int nodeId,
        int page)
        {
            string url =
                "https://secure1.greenstoneplus.com/APIGateway/EnvironmentInput/files";

            _httpClient.DefaultRequestHeaders.Clear();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token);

            var requestBody = new
            {
                viewId = 3,
                nodeId = nodeId,
                includeHierarchy = true,

                pagination = new
                {
                    page = page,
                    pageSize = 500
                }
            };

            var content =
                new StringContent(
                    JsonSerializer.Serialize(requestBody),
                    Encoding.UTF8,
                    "application/json");

            HttpResponseMessage response;

            int retryCount = 0;

            while (true)
            {
                content = new StringContent(
                    JsonSerializer.Serialize(requestBody),
                    Encoding.UTF8,
                    "application/json");

                response =
                    await _httpClient.PostAsync(url, content);

                if ((int)response.StatusCode != 429)
                    break;

                retryCount++;

                Log.Information(
                    $"429 received. Retry {retryCount}");

                await Task.Delay(10000);

                if (retryCount >= 5)
                {
                    Log.Information(
                        $"Skipping Node {nodeId} Page {page}");

                    return new List<FileRecord>();
                }
            }

            if (!response.IsSuccessStatusCode)
            {
                string errorText =
                    await response.Content.ReadAsStringAsync();

                Log.Information(
                    $"Node {nodeId}, Page {page}");

                Log.Information(
                    $"Status: {(int)response.StatusCode}");

                Log.Information(errorText);

                return new List<FileRecord>();
            }

            string json =
                await response.Content.ReadAsStringAsync();

            var result =
                JsonSerializer.Deserialize<FilesResponse>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return result?.Data?.Data
                ?? new List<FileRecord>();
        }

        //Inputfiles
        public async Task<List<InputRecord>>
    GetInputForFile(
        string token,
        int fileId,
        string activityType)
        {
            List<InputRecord> allRows = new();

            int page = 1;
            bool hasMoreRows = true;

            while (hasMoreRows)
            {
                var pageRows =
                    await GetInputPage(
                        token,
                        fileId,
                        activityType,
                        page);

                allRows.AddRange(pageRows);

                Log.Information(
                    $"File {fileId} Page {page} Rows {pageRows.Count}");

                hasMoreRows =
                    pageRows.Count == 500;

                page++;
            }

            return allRows;
        }

        private async Task<List<InputRecord>>
    GetInputPage(
        string token,
        int fileId,
        string activityType,
        int page)
        {
            string url =
                "https://secure1.greenstoneplus.com/APIGateway/EnvironmentInput/get";

            _httpClient.DefaultRequestHeaders.Clear();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token);

            var requestBody = new
            {
                fileId = fileId,
                activityType = activityType,

                pagination = new
                {
                    page = page,
                    pageSize = 500
                }
            };

            var content =
                new StringContent(
                    JsonSerializer.Serialize(requestBody),
                    Encoding.UTF8,
                    "application/json");

            HttpResponseMessage response = null!;

            int retryCount = 0;

            while (retryCount < 5)
            {
                try
                {
                    content = new StringContent(
                        JsonSerializer.Serialize(requestBody),
                        Encoding.UTF8,
                        "application/json");

                    response =
                        await _httpClient.PostAsync(url, content);

                    break;
                }
                catch (HttpRequestException ex)
                {
                    retryCount++;

                    Log.Information(
                        $"Retry {retryCount} for FileId {fileId}");

                    Log.Information(ex.Message);

                    await Task.Delay(10000);
                }
            }

            if (response == null)
            {
                return new List<InputRecord>();
            }

            if (!response.IsSuccessStatusCode)
            {
                Log.Information(
                    $"Failed FileId={fileId}");

                return new List<InputRecord>();
            }

            string json =
                await response.Content.ReadAsStringAsync();

            var result =
                JsonSerializer.Deserialize<InputResponse>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return result?.Data?.PagedInputFiles?.Data
                   ?? new List<InputRecord>();
        }


        public async Task<List<ConsumptionRecord>> GetElectricityNonGridConsumption(
     string token,
     int year)
        {
            string url =
                "https://secure1.greenstoneplus.com/APIGateway/ExportConsumptionData/ElectricityNonGrid";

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

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                string errorText = await response.Content.ReadAsStringAsync();

                Log.Information($"Year {year} failed");
                Log.Information(errorText);

                return new List<ConsumptionRecord>();
            }

            string json = await response.Content.ReadAsStringAsync();
            File.WriteAllText(
              $@"C:\Temp\ElectricityNonGridConsumption_{year}.json",
              json);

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

            Log.Information(
                $"Electricity Non Grid Year {year}: {rows.Count} records");
            File.WriteAllText(
               $@"C:\Temp\ElectricityNonGridEmission_{year}.json",
               json);

            return rows;
        }


        // emission
        public async Task<List<EmissionRecord>> GetElectricityNonGridEmission(
     string token,
     int year)
        {
            string url =
                "https://secure1.greenstoneplus.com/APIGateway/ExportEmissionData/ElectricityNonGrid";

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

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            var response =
                await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                string errorText =
                    await response.Content.ReadAsStringAsync();

                Log.Information($"Year {year} failed");
                Log.Information(errorText);

                return new List<EmissionRecord>();
            }

            string json =
                await response.Content.ReadAsStringAsync();

            File.WriteAllText(
                $@"C:\Temp\ElectricityNonGridEmission_{year}.json",
                json);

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
            }

            Log.Information(
                $"Electricity Non Grid Emission Year {year}: {rows.Count}");

            return rows;
        }


    }
}