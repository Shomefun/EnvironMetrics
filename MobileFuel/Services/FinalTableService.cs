using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using Serilog;

namespace MobileFuel_extraction.Services
{
    public class FinalTableService
    {
        private readonly string _connectionString;

        public FinalTableService(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task LoadFinalTable()
        {
            using var con = new SqlConnection(_connectionString);

            await con.OpenAsync();

            Log.Information($"MobileFuel Final Database: {con.Database}");

            var rows = await con.ExecuteAsync("dbo.USP_T_MOBILE_FUEL_DATA_TEST",

                                       commandType: CommandType.StoredProcedure,

                                       commandTimeout: 0);

            Log.Information($"MobileFuel final table loaded successfully with result: {rows}");
        }
    }
}
