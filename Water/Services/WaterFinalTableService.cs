using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Water_extraction.Services
{
    public class WaterFinalTableService
    {
        private readonly string _connectionString;

        public WaterFinalTableService(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task LoadFinalTable()
        {
            using var con = new SqlConnection(_connectionString);

            await con.OpenAsync();

            Console.WriteLine($"Database: {con.Database}");


            var rows = await con.ExecuteAsync("dbo.USP_T_WATER_DATA",

                                       commandType: CommandType.StoredProcedure,

                                       commandTimeout: 0);

            Console.WriteLine($"ExecuteAsync Result: {rows}");

            Console.WriteLine(
                "Water final table loaded successfully.");


        }
    }
}
