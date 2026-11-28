using System;
using System.Diagnostics;

public class ListingActivity : Activity
{
    private int? _count;

    private List<string> _prompts = new List<string>{
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?",
    };


    public ListingActivity()
    {
        _name = "Listing Activity";
        _description = "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.";
    }

    public void Run()
    {
        List<string> responses;

        Console.Clear();

        DisplayStartingMessage();

        Console.Clear();

        Console.WriteLine("List as many responses to the following promp as you can.");

        Console.WriteLine($"---{GetRandomPrompt()}---");

        CountDown(10);
        Console.WriteLine("Begin");

        responses = GetListFromUser();


        Console.WriteLine($"You gave {responses.Count} responses.");
        
        DisplayEndingMessage();



    }

    public string GetRandomPrompt()
    {
        Random rand = new Random();
        int prompt = rand.Next(_prompts.Count);

        return _prompts[prompt];
    }

    public List<string> GetListFromUser()
    {
        List<string> responses = new List<string>();


        DateTime startTime = DateTime.Now;
        DateTime futureTime = startTime.AddSeconds((double)_time);
        DateTime currentTime = startTime;

        while(currentTime < futureTime)
        {
            Console.Write("> ");
            responses.Add(Console.ReadLine());
            
            
            currentTime = DateTime.Now;
        };

        return responses;
    }
}