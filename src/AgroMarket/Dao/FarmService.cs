namespace AgroMarket.Dao;
using AgroMarket.Entity;

public interface FarmService
{
    public static void GetFarmByTd(int FarmID){}
    public static void GetAllFarms(){}

    public static void AddFarm(Farm FarmData){}

    public static void UpdateFarm(string ch,string data,int farmId){}

    public static void DeleteFarm(int FarmId) {}
}