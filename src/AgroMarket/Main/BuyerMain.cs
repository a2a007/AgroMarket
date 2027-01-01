using AgroMarket.Dao;
using AgroMarket.Entity;

namespace AgroMarket.Main;
class BuyerMain
{
    public static void addBuyer()
    {
         Console.WriteLine("Enter BusinessName");
        string BusinessName = Console.ReadLine();

        Console.WriteLine("Enter ContactEmail");
        string ContactEmail = Console.ReadLine();

         Console.WriteLine("Enter City");
        string City = Console.ReadLine();

        Buyer b1=IBuyerServices.validate_buyer(BusinessName,ContactEmail,City);
        IBuyerServices.AddBuyer(b1);
    }
    public static void updatechoice()
    {
        
    } 
    public static void deletebyId()
    {
        Console.Write("Enter the id to find");
        string BuyerId = Console.ReadLine();
        int id =IBuyerServices.vaildBuyerID(BuyerId);
        IBuyerServices.DeleteBuyer(id);
    }
    public static void getId()
    {
        Console.Write("Enter the id to find");
        string BuyerId = Console.ReadLine();
        int id =IBuyerServices.vaildBuyerID(BuyerId);
        IBuyerServices.GetBuyerByTd(id);
    }

    public static void Buyer_main()
    {
        while (true)
        {
            Console.WriteLine("Enter\n 1->to add Farms\n2->update Farm \n3-> Get all Farms \n4->get by id \n5->delete farm");
            String choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    {
                        addBuyer();
                        break;
                    }
                case "2":
                    {
                        updatechoice();
                        break;
                    }
                case "3":
                    {
                        
                        break;
                    }
                case "4":
                    {
                        getId();
                        break;
                    }
                case "5":
                    {
                        deletebyId();
                        break;
                    }
            }
        }
    }
}