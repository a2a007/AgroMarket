namespace  AgroMarket.Main;
using AgroMarket.Dao;
using AgroMarket.Entity;

public class CropMain
{
    public static void input_crop()
    {
         Console.WriteLine("Enter CropName");
        string CropName = Console.ReadLine() ?? string.Empty;

        Console.WriteLine("Enter FarmId");
        string farmid = Console.ReadLine() ?? string.Empty;

        Crop c1=ICropServices.validate_crop(CropName,farmid);
        ICropServices.add_crop(c1);
    }

    public static void delete_crop()
    {
        Console.Write("Enter the id to delete");
        string cropid = Console.ReadLine()?? string.Empty;
        int id =ICropServices.validate_id(cropid);
        ICropServices.delete_Crop(id);
    }

    public static void searchbyid()
    {
        Console.Write("Enter the id to find");
        string cropid = Console.ReadLine()?? string.Empty;
        int id =ICropServices.validate_id(cropid);
        ICropServices.searchbyid(id);
    }

    public static void update_Crop()
    {
        
    }
     public static void Crop_main()
    {
        while (true)
        {
            Console.WriteLine("Enter\n 1->to add crop\n2->update crop \n3-> Get all crops \n4->get by id \n5->delete crop\n6->exit menu");
            String choice = Console.ReadLine()?? string.Empty;
            if(string.IsNullOrWhiteSpace(choice))
                throw new Exception("Invlaid choice inout");
            switch (choice)
            {
                case "1":
                    {
                        input_crop();
                        break;
                    }
                case "2":
                    {
                        update_Crop();
                        break;
                    }
                case "3":
                    {
                        ICropServices.GetAllCrop();
                        break;
                    }
                case "4":
                    {
                        searchbyid();
                        break;
                    }
                case "5":
                    {
                        delete_crop();
                        break;
                    }
                case "6":
                    {
                        return;
                    }
                default:
                    {
                        Console.WriteLine("invalid choice");
                        break;
                    }
            }
        }
    }
}