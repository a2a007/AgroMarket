namespace AgroMarket.Dao;
using AgroMarket.Entity;

public interface CropServices
{
    public static void GetCropByTd(int CropId){}
    public static void GetAllCrop(){}

    public static void AddCrop(Crop CropData){}

    public static void UpdateCrop(string ch,string data,int CropId){}

    public static void DeleteCrop(int CropId) {}
}