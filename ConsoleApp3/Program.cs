using DataBuissnessLayer.EntityManager;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#region Connection string from configuration    
            //string? ConnectionString = new ConfigurationBuilder().AddJsonFile("AppSetting.json").Build().GetSection("ConnectionString").Value;
            //SqlConnection sqlConnection = new SqlConnection(ConnectionString);
            //#endregion
            //#region Using Connected Mode
            ////SqlCommand sqlCommand = new SqlCommand("select *from student", sqlConnection);
            ////SqlCommand sqlCommand1 = new SqlCommand("exec InsertStudent @name='ahmed',@age=25,@deptId=20251 ", sqlConnection);
            ////sqlConnection.Open();

            ////sqlCommand1.ExecuteNonQuery();
            ////SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            ////while(sqlDataReader.Read())
            ////{
            ////    Console.WriteLine($"{sqlDataReader["Id"]} {sqlDataReader["std_name"]} {sqlDataReader["std_age"]}");
            ////}
            ////sqlConnection.Close();


            //#endregion
            //#region Using Disconnected Mode
            //string sqlcommand = "select *from student";
            //SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlcommand, sqlConnection);
            //DataTable dataTable = new DataTable(sqlcommand);
            //sqlDataAdapter.Fill(dataTable);
            ////dataTable.Rows.Add(101, "sara", 22, 20252);
            //dataTable.Rows[0]["std_name"] = "ali";
            //foreach (DataRow row in dataTable.Rows)
            //{
            //    Console.WriteLine($"{row[0]} \t{row[1]}\t{row[2]}");
            //}
            //sqlDataAdapter.Update(dataTable);
            //#endregion
           StudentManager.Print(StudentManager.GetAll());

        }
    }
}
