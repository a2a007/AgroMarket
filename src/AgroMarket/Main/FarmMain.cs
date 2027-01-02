namespace  AgroMarket.Main;
using AgroMarket.Dao;
using AgroMarket.Entity;
using Microsoft.Data.SqlClient;
using System;
using AgroMarket.Entity;

class FarmMain
{
     public static void addFarm()
    {
        // Console.WriteLine("Enter FarmId");
        // int FarmId = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter FarmName");
        string Farmname = Console.ReadLine();

        Console.WriteLine("Enter OwnerName");
        string OwnerName = Console.ReadLine();

         Console.WriteLine("Enter Region");
        string Region = Console.ReadLine();

        // Farm f1 = new Farm(Farmname,OwnerName,Region);

       Farm f2 = IFarmService.validFarm(Farmname,Region,OwnerName);
        IFarmService.AddFarm(f2);
    }


    public static void getId()
    {
        Console.Write("Enter the id to find");
        string farmId = Console.ReadLine();
        int id =IFarmService.vaildFarmID(farmId);
        FarmService.GetFarmByTd(id);
    }

    public static void deletebyId()
    {
        Console.Write("Enter the id to find");
        string farmId = Console.ReadLine();
        int id =IFarmService.vaildFarmID(farmId);
        IFarmService.DeleteFarm(id);
    }
    public static void updatechoice()
    {
        Console.WriteLine("enter\n 1->update FarmName\n2->update Region\n3->update ownername");
        string ch=Console.ReadLine();
        
        Console.WriteLine("Enter FarmId to update");
        string id=Console.ReadLine();
        
        Console.WriteLine("Enter data to update");
        string data=Console.ReadLine();
        
        int i=IFarmService.vaildFarmID(id);
        IFarmService.UpdateFarm(ch,data,i);
    }

    public static void Farm_main()
    {
        // try
        // {
        //     SqlConnection consql = DBConnection.GetSqlConnection();
        //     consql.Open();
        //     Console.WriteLine("Connected successfully");
        //     consql.Dispose();
        // }
        // catch(SqlException e)
        // {
        //     Console.WriteLine(e.Message);
        // }
        while (true)
        {
            Console.WriteLine("Enter\n 1->to add Farms\n2->update Farm \n3-> Get all Farms \n4->get by id \n5->delete farm\n6->return to main menu");
            String choice = Console.ReadLine();
            if(string.IsNullOrWhiteSpace(choice))
                throw new ArgumentException("Invlaid input");
            switch (choice)
            {
                case "1":
                    {
                        addFarm();
                        break;
                    }
                case "2":
                    {
                        updatechoice();
                        break;
                    }
                case "3":
                    {
                        IFarmService.GetAllFarms();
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
                        Console.WriteLine("invlaid choice");
                        break;
                    }
            }
        }
    }
}