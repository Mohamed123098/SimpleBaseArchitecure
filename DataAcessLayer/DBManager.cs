using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcessLayer
{
    public static class DBManager
    {
       static SqlDataAdapter sqlDataAdapter;
        static DataTable dataTable;
       static string? connectionString = new ConfigurationBuilder()
            .AddJsonFile("AppSetting.json")
            .Build()
            .GetSection("ConnectionString")
            .Value;
       static SqlConnection sqlConnection;
        static DBManager()
        {
            sqlConnection = new SqlConnection(connectionString);
        }
        public static DataTable ExecuteSelectCommand(string sqlCommand)
        {
            sqlDataAdapter = new SqlDataAdapter(sqlCommand, sqlConnection);
            dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            return dataTable;
        }
        public static int ExecuteNonQuery(string sqlCommand)
        {
            SqlCommand command = new SqlCommand(sqlCommand, sqlConnection);
            sqlConnection.Open();
            int result = command.ExecuteNonQuery();
            sqlConnection.Close();
            return result;
        }

    }
}
