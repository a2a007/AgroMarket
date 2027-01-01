namespace AgroMarket.Dao;

using System.Data;
using System.Data.Common;
using System.Data.SqlTypes;
using AgroMarket.Entity;
using Microsoft.Data.SqlClient;

public class IFarmService : FarmService
{
    public static Farm validFarm(string FarmName,string Region,string OwnerName)
    {
        // if(int.(data.FarmId) || )
        // if(string.IsNullOrWhiteSpace(data.FarmName) || data.FarmName.Length<=100)
            // throw new Exception("Invalid farmName");
        if(string.IsNullOrWhiteSpace(Region) || Region.Length<=50)
            throw new Exception("Invalid Region");
        if(string.IsNullOrWhiteSpace(OwnerName) || OwnerName.Length<=100)
            throw new Exception("Invalid farmName");
        Farm f1 = new Farm(FarmName.Trim(),Region.Trim(),OwnerName.Trim());
        return f1;
    }

    public static int vaildFarmID(string farmId)
    {
        if(string.IsNullOrWhiteSpace(farmId))
            throw new ArgumentException("FarmID cannot be null");
        return int.Parse(farmId);
    }

    public static void AddFarm(Farm FarmData)
    {
        try
        {
            using(SqlConnection con = DBConnection.GetSqlConnection()){
                con.Open();
                using(SqlCommand cmd = new SqlCommand("dbo.insert_farm", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                
                    // cmd.Parameters.Add("FarmId",SqlDbType.VarChar,100).Value=FarmData.FarmId;
                    cmd.Parameters.Add("FarmName",SqlDbType.VarChar,100).Value=FarmData.FarmName;
                    cmd.Parameters.Add("Region",SqlDbType.VarChar,50).Value = FarmData.Region;
                    cmd.Parameters.Add("OwnerName",SqlDbType.VarChar,100).Value = FarmData.OwnerName;
                    int rows = cmd.ExecuteNonQuery();
                    if(rows<0)
                        throw new Exception("No rows added");
                    else
                        Console.WriteLine("Sucessfully added rows");
                }
            }
            GetAllFarms();
        }
        catch(SqlTypeException e)
        {
            Console.WriteLine(e.Message);
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }


    //search for farmid existense
    public static Farm SearchFarmById(int FarmID)
    {
         try{
        using (SqlConnection con = DBConnection.GetSqlConnection())
        {
            con.Open();
            using(SqlCommand cmd = new SqlCommand("display_farms", con))
            {
                cmd.CommandType=CommandType.StoredProcedure;
                cmd.Parameters.Add("@FarmId",SqlDbType.Int).Value = FarmID;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                        if (reader.Read())
                        {
                            return new Farm(
                                reader["FarmName"].ToString() ?? string.Empty,
                                reader["OwnerName"].ToString()  ?? string.Empty,
                                reader["Region"].ToString() ?? string.Empty
                                );
                        }
                }
            }
        }
        }
        catch(SqlTypeException e)
        {
            Console.WriteLine(e.Message);
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }
        return null;
    }

    //print get by id
    public static void GetFarmByTd(int FarmID)
    {
        Farm f1 = SearchFarmById(FarmID);
        if(f1 is not null)
        {
            Console.WriteLine(f1.FarmName+" "+f1.Region+" "+f1.OwnerName);
        }
        else
            Console.WriteLine("no data found");
        //  try{
        // using (SqlConnection con = DBConnection.GetSqlConnection())
        // {
        //     con.Open();
        //     using(SqlCommand cmd = new SqlCommand("display_farms", con))
        //     {
        //         cmd.CommandType=CommandType.StoredProcedure;
        //         cmd.Parameters.Add("@FarmId",SqlDbType.Int).Value = FarmID;
        //         using (SqlDataReader reader = cmd.ExecuteReader())
        //         {
        //                 if (reader.Read())
        //                 {
        //                     return new Farm(
        //                         reader["FarmName"].ToString() ?? string.Empty,
        //                         reader["OwnerName"].ToString()  ?? string.Empty,
        //                         reader["Region"].ToString() ?? string.Empty
        //                         );
        //                 }
        //         }
        //     }
        // }
        // }
        // catch(SqlTypeException e)
        // {
        //     Console.WriteLine(e.Message);
        // }
        // catch(Exception e)
        // {
        //     Console.WriteLine(e.Message);
        // }
        // return null;
    }

    public static void GetAllFarms()
    {
        try{
        using (SqlConnection con = DBConnection.GetSqlConnection())
        {
            con.Open();
            using(SqlCommand cmd = new SqlCommand("display_farms", con))
            {
                cmd.CommandType=CommandType.StoredProcedure;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                     Console.WriteLine();
                    // if(reader.Read()){
                    Console.WriteLine("FarmID   |FarmName    |Region   |OwnerName");
                     Console.WriteLine();
                    while (reader.Read())
                    {
                        Console.WriteLine(reader["FarmId"]+"  "+reader["FarmName"]+"   "+reader["Region"]+"   "+reader["OwnerName"]);
                        // Console.Write();
                        // Console.Write();
                        // Console.Write();
                    }
                    // }
                    // else
                    //     Console.WriteLine("No data exists");
                     Console.WriteLine();
                }
            }
        }
        }
        catch(SqlTypeException e)
        {
            Console.WriteLine(e.Message);
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    public static void UpdateFarm(string ch,string data,int farmId)
    {
         string FarmName=string.Empty;
         string Region=string.Empty;
         string OwnerName=string.Empty;
        if(ch=="1")
            FarmName=data;
        else if (ch=="2")
            Region=data;
        else 
            OwnerName=data;
        try
        {
            
            using(SqlConnection con = DBConnection.GetSqlConnection()){
                con.Open();
                using(SqlCommand cmd = new SqlCommand("dbo.update_farm", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    Console.Write("entered stored pro");
                    cmd.Parameters.Add("FarmId",SqlDbType.VarChar,100).Value=farmId;
                    cmd.Parameters.Add("FarmName",SqlDbType.VarChar,100).Value=FarmName;
                    cmd.Parameters.Add("Region",SqlDbType.VarChar,50).Value = Region;
                    cmd.Parameters.Add("OwnerName",SqlDbType.VarChar,100).Value = OwnerName;
                    int rows = cmd.ExecuteNonQuery();
                    if(rows<0)
                        throw new Exception("No rows updated");
                    else
                        Console.WriteLine("Sucessfully updated rows");
                }
            }
            // GetAllFarms();
        }
        catch(SqlTypeException e)
        {
            Console.WriteLine(e.Message);
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }
       
    }
    public static void DeleteFarm(int FarmId)
    {
        if(SearchFarmById(FarmId) is not null){

        try{
        using (SqlConnection con = DBConnection.GetSqlConnection())
        {
            con.Open();
            using(SqlCommand cmd = new SqlCommand("display_farms", con))
            {
                cmd.CommandType=CommandType.StoredProcedure;
                cmd.Parameters.Add("FarmId",SqlDbType.Int).Value=FarmId;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                     Console.WriteLine();
                    // if(reader.Read()){
                    Console.WriteLine("FarmID   |FarmName    |Region   |OwnerName");
                     Console.WriteLine();
                    while (reader.Read())
                    {
                        Console.WriteLine(reader["FarmId"]+"  "+reader["FarmName"]+"   "+reader["Region"]+"   "+reader["OwnerName"]);
                        // Console.Write();
                        // Console.Write();
                        // Console.Write();
                    }
                    // }
                    // else
                    //     Console.WriteLine("No data exists");
                     Console.WriteLine();
                }
            }
        }
        }
        catch(SqlTypeException e)
        {
            Console.WriteLine(e.Message);
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
    else
    {
        Console.WriteLine("no farmId exists");
        return;
    }
    }
    
}