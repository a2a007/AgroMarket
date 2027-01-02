public abstract class Produce
{
    private int _ProduceId;
    private int _CropId;
    private int _quantityKg;
    private int _priceperkg;
    private DateTime _bestbeforedate;
    private DateTime _harvestdate;

    public int ProduceId {get => _ProduceId;set => _ProduceId=value; }

    public int CropId {get => _CropId;set => _CropId=value; }

    public int QuantityKg{
        get => _quantityKg;
        set{
                if(_quantityKg<0)
                        throw new ArgumentException("QuantityKg cannot be negative");
            _quantityKg=value;
        }
    }

    public int PriceperKg
    {
        get=>_priceperkg;
        set
        {
            if(_priceperkg<0)
                throw new Exception("price cannot be zero or negative");
        }
    }

    

}