namespace AgroMarket.Dao;

using System.Data;
using System.Data.Common;
using System.Data.SqlTypes;
using AgroMarket.Entity;
using Microsoft.Data.SqlClient;
public class IBuyerServices : BuyerServices
{
    public static Buyer validate_buyer(string BusinessName,string ContactEmail,string City)
    {
        if(string.IsNullOrWhiteSpace(BusinessName) || BusinessName.Length>100)
            throw new ArgumentException("invalid input for businessName");
         if(string.IsNullOrWhiteSpace(ContactEmail) || ContactEmail.Length>100)
            throw new ArgumentException("invalid input for ContactEmail");   
        if(string.IsNullOrWhiteSpace(City) || City.Length>50)
            throw new ArgumentException("invalid input for City");

        return new Buyer(BusinessName,ContactEmail,City);
    }

    public static int vaildBuyerID(string buyerId)
    {
        if(string.IsNullOrWhiteSpace(buyerId) || buyerId.Any(char.IsLetter))
            throw new ArgumentException("buyerId cannot be null or cannot contain letter");
        return int.Parse(buyerId);
    }
    public static void AddBuyer(Buyer BuyerData)
    {
        try
        {
            using(SqlConnection con = DBConnection.GetSqlConnection()){
                con.Open();
                using(SqlCommand cmd = new SqlCommand("dbo.insert_buyer", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                
                    // cmd.Parameters.Add("FarmId",SqlDbType.VarChar,100).Value=FarmData.FarmId;
                    cmd.Parameters.Add("BusinessName",SqlDbType.VarChar,100).Value=BuyerData.BusinessName;
                    cmd.Parameters.Add("ContactEmail",SqlDbType.VarChar,50).Value = BuyerData.ContactEmail;
                    cmd.Parameters.Add("City",SqlDbType.VarChar,100).Value = BuyerData.City;
                    int rows = cmd.ExecuteNonQuery();
                    if(rows<0)
                        throw new Exception("No rows added");
                    else
                        Console.WriteLine("Sucessfully added rows");
                }
            }
            GetAllBuyers();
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

    public static void GetAllBuyers()
    {
        try{
        using (SqlConnection con = DBConnection.GetSqlConnection())
        {
            con.Open();
            using(SqlCommand cmd = new SqlCommand("display_buyer", con))
            {
                cmd.CommandType=CommandType.StoredProcedure;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                     Console.WriteLine();
                    // if(reader.Read()){
                    Console.WriteLine("BuyerID   |BusinessName    |ContactEmail   |City");
                     Console.WriteLine();
                    while (reader.Read())
                    {
                        Console.WriteLine(reader["BuyerId"]+"  "+reader["BusinessName"]+"   "+reader["ContactEmail"]+"   "+reader["City"]);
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
     public static Buyer SearchBuyerById(int BuyerId)
    {
         try{
        using (SqlConnection con = DBConnection.GetSqlConnection())
        {
            con.Open();
            using(SqlCommand cmd = new SqlCommand("display_buyer", con))
            {
                cmd.CommandType=CommandType.StoredProcedure;
                cmd.Parameters.Add("@BuyerId",SqlDbType.Int).Value = BuyerId;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                        if (reader.Read())
                        {
                            return new Buyer(
                                reader["BusinessName"].ToString() ?? string.Empty,
                                reader["ContactEmail"].ToString()  ?? string.Empty,
                                reader["City"].ToString() ?? string.Empty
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
    public static void GetBuyerByTd(int BuyerId)
    {
        Buyer f1 = SearchBuyerById(BuyerId);
        if(f1 is not null)
        {
            Console.WriteLine(f1.BusinessName+" "+f1.ContactEmail+" "+f1.City);
        }
        else
            Console.WriteLine("no data found");
    }
    public static void DeleteBuyer(int BuyerId)
    {
        if(SearchBuyerById(BuyerId) is not null){

        try{
        using (SqlConnection con = DBConnection.GetSqlConnection())
        {
            con.Open();
            using(SqlCommand cmd = new SqlCommand("delete_buyer", con))
            {
                cmd.CommandType=CommandType.StoredProcedure;
                cmd.Parameters.Add("BuyerId",SqlDbType.Int).Value=BuyerId;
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
        Console.WriteLine("no BuyerId exists");
        return;
    }
    }
    
}