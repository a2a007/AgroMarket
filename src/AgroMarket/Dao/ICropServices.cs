namespace AgroMarket.Dao;

using System.Data;
using System.Data.Common;
using System.Data.SqlTypes;
using AgroMarket.Entity;
using Microsoft.Data.SqlClient;

public class ICropServices : CropServices
{
        public static Crop validate_crop(string cropName,string farmId)
    {
        if(string.IsNullOrWhiteSpace(cropName) || cropName.Length>100)
            throw new ArgumentException("Invalid input for cropname");
        int id=validate_id(farmId);
        if(IBuyerServices.SearchBuyerById(id) is null)
            throw new Exception("FarmId does not exist");
        return new Crop(cropName,id);
    }
    public static int validate_id(string id)
    {
         if(string.IsNullOrWhiteSpace(id) || id.Any(char.IsLetter))
            throw new ArgumentException("id cannot be null or cannot contain letter");
        return int.Parse(id);
    }

    public static void add_crop(Crop c1)
    {
       try
        {
            using(SqlConnection con = DBConnection.GetSqlConnection()){
                con.Open();
                using(SqlCommand cmd = new SqlCommand("dbo.insert_Crop", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                
                    // cmd.Parameters.Add("FarmId",SqlDbType.VarChar,100).Value=FarmData.FarmId;
                    cmd.Parameters.Add("BusinessName",SqlDbType.VarChar,100).Value=c1.CropName;
                    cmd.Parameters.Add("ContactEmail",SqlDbType.Int).Value = c1.FarmId;
                    // cmd.Parameters.Add("City",SqlDbType.VarChar,100).Value = c1.City;
                    int rows = cmd.ExecuteNonQuery();
                    if(rows<0)
                        throw new Exception("No rows added");
                    else
                        Console.WriteLine("Sucessfully added rows");
                }
            }
            GetAllCrop();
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
    public static void GetAllCrop()
    {
        try{
        using (SqlConnection con = DBConnection.GetSqlConnection())
        {
            con.Open();
            using(SqlCommand cmd = new SqlCommand("display_crop", con))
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
                        Console.WriteLine(reader["CropId"]+"  "+reader["CropName"]+"   "+reader["FarmId"]+"   "+reader["OwnerName"]);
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

    public static Crop searchbyid(int cropid)
    { try{
        using (SqlConnection con = DBConnection.GetSqlConnection())
        {
            con.Open();
            using(SqlCommand cmd = new SqlCommand("display_crop", con))
            {
                cmd.CommandType=CommandType.StoredProcedure;
                cmd.Parameters.Add("@CropId",SqlDbType.Int).Value = cropid;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                        if (reader.Read())
                        {
                            return new Crop(
                                // reader["CropId"].ToString() ?? string.Empty,
                                reader["CropName"].ToString()  ?? string.Empty,
                                Convert.ToInt32(reader["FarmId"])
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
    public static void GetCropByTd(int cropid)
    {
        Crop c1=searchbyid(cropid);
        if(c1 is null)
        {
            Console.WriteLine("no matching data found");
            return;
        }
        Console.WriteLine(c1.CropName+"  "+c1.FarmId);
    }

    public static void delete_Crop(int cropid)
    {
        if(searchbyid(cropid) is not null){

        try{
        using (SqlConnection con = DBConnection.GetSqlConnection())
        {
            con.Open();
            using(SqlCommand cmd = new SqlCommand("delete_Crop", con))
            {
                cmd.CommandType=CommandType.StoredProcedure;
                cmd.Parameters.Add("FarmId",SqlDbType.Int).Value=cropid;
                int rows = cmd.ExecuteNonQuery();
                    if(rows<0)
                        throw new Exception("No rows deleted");
                    else
                        Console.WriteLine("Sucessfully deleted rows");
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
        Console.WriteLine("no cropid exists");
        return;
    }
    }
    
}