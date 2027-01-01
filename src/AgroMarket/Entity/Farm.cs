using System.Globalization;

namespace AgroMarket.Entity;

public class Farm
{
    private int _farmId;
    private String _farmName;
    private String _region;
    private String _ownerName;
    private List<int>_ListProduce = new List<int>();

    public Farm(string _farmName,string _ownerName,string _region)
    {
        // this._farmId = _farmId;
        this._farmName=_farmName;
        this._ownerName=_ownerName;
        this._region=_region;
    }

    public int FarmId{ get ; set ;}
    public String FarmName{ get => _farmName; 
    set {
        if(string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Farmname cannot be null or only whitespace");
        _farmName = value; 
        }
    }
    public String Region{ 
        get => _region; 
        set{
            if(String.IsNullOrWhiteSpace(value))
                throw new ArgumentException("_region Cannot be null or whiteSpace");
            _region = value;
            }
        }
    
    public String OwnerName
    {
        get => _ownerName;
        set
        {
            if(string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("_ownerName cannot be null or only whitespace");
            _ownerName = value;
        }
    }

    public List<int> ListedProduce { get => _ListProduce; set => _ListProduce = value; }
}