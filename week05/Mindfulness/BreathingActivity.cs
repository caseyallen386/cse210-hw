using System;
using System.Diagnostics;

public class BreathingActivity : Activity
{
    
    public BreathingActivity()
    {
        _name = "Breathing Activity";
        _description = "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.";
    }

    public void Run()
    {
        
        Console.Clear();

        DisplayStartingMessage();

        Console.Clear();

        DateTime startTime = DateTime.Now;
        DateTime futureTime = startTime.AddSeconds((double)_time);
        DateTime currentTime = startTime;

        while(currentTime < futureTime)
        {
            
            Console.WriteLine("Breath In...");
            CountDown(5);
            Console.Clear();
            Console.WriteLine("Hold it...");
            CountDown(3);
            Console.Clear();
            Console.WriteLine("Breath Out...");
            CountDown(5);
            Console.WriteLine("Hold it...");
            CountDown(3);

            Console.Clear();
            currentTime = DateTime.Now;
        };    


        DisplayEndingMessage();    

    }


}