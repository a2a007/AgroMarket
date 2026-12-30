using Microsoft.Data.SqlClient;
using System;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            SqlConnection consql = DBConnection.GetSqlConnection();
            consql.Open();
            Console.WriteLine("Connected successfully");
            consql.Dispose();
        }
        catch(SqlException e)
        {
            Console.WriteLine(e.Message);
        }
        
    }
}