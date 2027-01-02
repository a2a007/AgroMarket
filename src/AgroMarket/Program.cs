using AgroMarket.Dao;
using AgroMarket.Entity;
using Microsoft.Data.SqlClient;
using System;
using AgroMarket.Main;
public class Program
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
        IFarmService.GetFarmByTd(id);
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

    public static void Main(string[] args)
    {
        // // try
        // // {
        // //     SqlConnection consql = DBConnection.GetSqlConnection();
        // //     consql.Open();
        // //     Console.WriteLine("Connected successfully");
        // //     consql.Dispose();
        // // }
        // // catch(SqlException e)
        // // {
        // //     Console.WriteLine(e.Message);
        // // }
        // while (true)
        // {
        //     Console.WriteLine("Enter\n 1->to add Farms\n2->update Farm \n3-> Get all Farms \n4->get by id \n5->delete farm");
        //     String choice = Console.ReadLine();
        //     switch (choice)
        //     {
        //         case "1":
        //             {
        //                 addFarm();
        //                 break;
        //             }
        //         case "2":
        //             {
        //                 updatechoice();
        //                 break;
        //             }
        //         case "3":
        //             {
        //                 IFarmService.GetAllFarms();
        //                 break;
        //             }
        //         case "4":
        //             {
        //                 getId();
        //                 break;
        //             }
        //         case "5":
        //             {
        //                 deletebyId();
        //                 break;
        //             }
        //     }
        // }

        
        while (true)
        {
            Console.WriteLine("Enter the choice \n1->Farm \n2->Buyer\n3->crop\n4->Produce");
            string ch=Console.ReadLine();
            switch (ch)
            {
                case "1":
                    {
                        FarmMain.Farm_main();
                        break;
                    }
                case "2":
                    {
                        BuyerMain.Buyer_main();
                        break;
                    }
                case "3":
                    {
                        CropMain.Crop_main();
                        break;
                    }
                case "4":
                    {
                        ProduceMain.produce_main();
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Invalid Choice");
                        break;
                    }
            }
        }
    }
}