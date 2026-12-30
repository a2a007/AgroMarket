using Microsoft.Data.SqlClient;

public class DBConnection{

    public static string SqlConnectionstring = 
@"Server=localhost;
          Database=demo;
          Trusted_Connection=True;
          TrustServerCertificate=True;";    
          public static SqlConnection GetSqlConnection()
    {
        return new SqlConnection(SqlConnectionstring);
    }
} 