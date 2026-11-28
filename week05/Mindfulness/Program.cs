using System;
using System.Diagnostics;



class Program
{

    public static List<string> menu = new List<string>
    {
        "Breathing Activity",
        "Listing Activity",
        "Reflecting Activity",
        "Exit"  
    };
    static void Main(string[] args)
    {
        //
        BreathingActivity breathingActivity = new BreathingActivity();
        ListingActivity listingActivity = new ListingActivity();
        ReflectingActivity reflectingActivity = new ReflectingActivity();

        bool runProgram = true;
       

        Console.WriteLine("Welcome to the Mindfulness Program!");

        Console.WriteLine("A Program to help you practice Mindfulness.");


        while (runProgram)
        {

            DisplayMenu();

            switch (GetMenuChoice())
            {
                case 0:
                    breathingActivity.Run();
                    break;
                case 1:
                    listingActivity.Run();
                    break;

                case 2:
                    reflectingActivity.Run();
                    break;

                case 3:
                    runProgram = false;
                    break;

                default:
                    runProgram = false;
                    break;

            }

            
            
        }

    }

    public static void DisplayMenu()
    {
        Console.WriteLine("Please enter an option:");

        for (int i = 0; i < menu.Count; i++)
        {
            Console.WriteLine($"{i+1}. {menu[i]}");
        }
        Console.Write("> ");
    }

    public static int GetMenuChoice()
    {
        var input = Console.ReadLine();
        

        if (int.TryParse(input, out int numbChoice ))
        {
            return numbChoice - 1;    
        }
        else
        {
            return menu.FindIndex(option => option.Contains(input, StringComparison.OrdinalIgnoreCase));   
        }
    }

}