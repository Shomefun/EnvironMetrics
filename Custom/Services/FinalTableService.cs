using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Custom_extraction.Services
{
    internal class FinalTableService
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

            var rows = await con.ExecuteAsync("dbo.USP_T_Custom_DATA",
                                                 commandType: CommandType.StoredProcedure,
                                                 commandTimeout: 0);

            Console.WriteLine($"ExecuteAsync Result: {rows}");

            Console.WriteLine(
                "Custom final table loaded successfully.");
        }
    }
}
