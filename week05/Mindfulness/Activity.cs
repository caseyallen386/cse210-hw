using System;

public class Activity
{
    

    protected string _name;
    protected string _description;

    protected int _time;

    public Activity()
    {
        _name = "test";
        _description = "test";

    }


    public Activity(string name, string description, int time)
    {

        _name = name;
        _description = description;
        _time = time;
        
    }

    public void DisplayStartingMessage()
    {
        Console.WriteLine(_name);
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        Console.Write($"How long, in seconds, would you like to do your {_name}: ");

        while (!int.TryParse(Console.ReadLine(), out _time)){
            Console.Write("Please only enter number, in seconds: ");
        }

        Console.Write("Getting Ready...");
        Spinner(5);
        
        Console.WriteLine("Start.");

        Thread.Sleep(350);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine("Well Done!");
        Console.WriteLine("");
        Console.WriteLine($"{_time}s of {_name}.");
    }

    public void Spinner(int seconds)
    {
        int sleepTime = 400;
        DateTime startTime = DateTime.Now;
        DateTime futureTime = startTime.AddSeconds(seconds);
        DateTime currentTime = startTime;

        while(currentTime < futureTime)
        {
            
            Console.Write("\\");
            Thread.Sleep(sleepTime);
            Console.Write("\b \b");
            Console.Write("-");
            Thread.Sleep(sleepTime);
            Console.Write("\b \b");
            Console.Write("/");
            Thread.Sleep(sleepTime);
            Console.Write("\b \b");
            Console.Write("|");
            Thread.Sleep(sleepTime);
            Console.Write("\b \b");
            currentTime = DateTime.Now;
        };
    }

    public void CountDown(int seconds)
    {
        int wait = 1000;
        int count = seconds;

        Console.Write("Counting...");
        while (count > 0)
        {
            Console.Write(count);
            Thread.Sleep(wait);
            Console.Write("\b \b");
            count--;
        }

        Console.SetCursorPosition(0, Console.CursorTop);
        Console.Write(new String(' ', Console.BufferWidth));
        
    }
}