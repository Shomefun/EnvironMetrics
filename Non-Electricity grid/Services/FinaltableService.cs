using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Serilog;
using System.Data;
using System.Transactions;

namespace Non_electricity_extraction.Services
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
         try
         {
            using var con = new SqlConnection(_connectionString);

            await con.OpenAsync();

            var rows = await con.ExecuteAsync("dbo.USP_T_NON_GRID_ELECTRICITY_DATA",
                                       commandType: CommandType.StoredProcedure,
                                       commandTimeout: 0);
         }
         catch (SqlException ex)
         {
            // Handle SQL Server-related errors
            Log.Fatal(ex,
                "SQL error while executing stored procedure {StoredProcedure}. Error Number: {ErrorNumber}",
                "dbo.USP_T_NON_GRID_ELECTRICITY_DATA",
                ex.Number);

            throw;
         }
         catch (Exception ex)
         {
            // Handle unexpected errors
            Log.Fatal(ex,
                "Unexpected error while executing stored procedure {StoredProcedure}",
                "dbo.USP_T_NON_GRID_ELECTRICITY_DATA");

            throw;
         }

      }
   }
}
