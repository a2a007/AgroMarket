using AgroMarket.Dao;
using AgroMarket.Entity;

namespace AgroMarket.Main;
class BuyerMain
{
    public static void addBuyer()
    {
         Console.WriteLine("Enter BusinessName");
        string BusinessName = Console.ReadLine()?? string.Empty;

        Console.WriteLine("Enter ContactEmail");
        string ContactEmail = Console.ReadLine()?? string.Empty;

         Console.WriteLine("Enter City");
        string City = Console.ReadLine()?? string.Empty;

        Buyer b1=IBuyerServices.validate_buyer(BusinessName,ContactEmail,City);
        IBuyerServices.AddBuyer(b1);
    }
    public static void updatechoice()
    {
        
    } 
    public static void deletebyId()
    {
        Console.Write("Enter the id to delete");
        string BuyerId = Console.ReadLine()?? string.Empty;
        int id =IBuyerServices.vaildBuyerID(BuyerId);
        IBuyerServices.DeleteBuyer(id);
    }
    public static void getId()
    {
        Console.Write("Enter the id to find");
        string BuyerId = Console.ReadLine()?? string.Empty;
        int id =IBuyerServices.vaildBuyerID(BuyerId);
        IBuyerServices.GetBuyerByTd(id);
    }

    public static void Buyer_main()
    {
        while (true)
        {
            Console.WriteLine("Enter\n 1->to add Buyer\n2->update Buyer \n3-> Get all Buyers \n4->get by id \n5->delete Buyer\n6->exit menu");
            String choice = Console.ReadLine()?? string.Empty;
            if(string.IsNullOrWhiteSpace(choice))
                throw new Exception("Invlaid choice inout");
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
                        IBuyerServices.GetAllBuyers();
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