namespace AgroMarket.Dao;
using AgroMarket.Entity;

public interface BuyerServices
{
    public static void GetBuyerByTd(int BuyerId){}
    public static void GetAllBuyers(){}

    public static void AddBuyer(Buyer buyers ){}

    public static void UpdateBuyer(string ch,string data,int BuyerId){}

    public static void DeleteBuyer(int BuyerId) {}
}