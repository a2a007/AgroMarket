
namespace AgroMarket.Entity;

public class Crop{
    private int _cropId;
    private string _CropName;
    private int _FarmId;

    public Crop(string _CropName,int _FarmId)
    {
        this._CropName=_CropName;
        this._FarmId=_FarmId;
    }
        public int CropId { get => _cropId; set => _cropId = value; }

     public String CropName { 
        get => _CropName; 
        set
        {
            if(String.IsNullOrWhiteSpace(value))
                throw new ArgumentException("CropName Cannot be a empty or space");
            _CropName=value;
        }
        }
    
        public int FarmId { get => _FarmId; set => _FarmId = value; }


}