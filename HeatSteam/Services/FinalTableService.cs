using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Heat_Steam.Services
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

            Console.WriteLine($"Database: {con.Database}");


            var rows = await con.ExecuteAsync("dbo.USP_T_HEAT_AND_STEAM_DATA",

                                       commandType: CommandType.StoredProcedure,

                                       commandTimeout: 0);

            Console.WriteLine($"ExecuteAsync Result: {rows}");

            Console.WriteLine(
                "Waste final table loaded successfully.");


        }
    }
}
