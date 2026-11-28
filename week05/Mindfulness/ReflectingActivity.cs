using System;
using System.Diagnostics;


public class ReflectingActivity : Activity
{
    private List<string> _prompts = new List<string>{
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    };

    private List<string> _questions = new List<string>{
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different than other times when you were not as successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?"
    };


    public ReflectingActivity()
    {
        _name = "Reflection Activity";
        _description= "his activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.";
    }

    public void Run()
    {

        
        Console.Clear();

        DisplayStartingMessage();

        Console.Clear();

        Console.WriteLine("Concider the following prompt:");
        Console.WriteLine();


        DisplayPrompt();    

        Console.WriteLine();

        Console.WriteLine("Press any key when you are ready...");
        Console.ReadKey();

        Console.WriteLine("Now that you have something in mind..."); 
        Console.WriteLine("I am going to ask you some questions, please answer them to yourself the best you can.");
        
        Spinner(10);

        Console.Clear();

        DateTime startTime = DateTime.Now;
        DateTime futureTime = startTime.AddSeconds((double)_time);
        DateTime currentTime = startTime;

        while(currentTime < futureTime)
        {
            
            DisplayQuestion();
            
            Spinner(10);

            Console.Clear();
            currentTime = DateTime.Now;
        };    


        DisplayEndingMessage();

    }

    public string GetRandomPrompt()
    {

        Random rand = new Random();
        int prompt = rand.Next(_prompts.Count);

        return _prompts[prompt];
    }

    public string GetRandomQuestion()
    {
        Random rand = new Random();
        int question = rand.Next(_questions.Count);

        return _questions[question];
    }

    public void DisplayPrompt()
    {
        Console.WriteLine($"---{GetRandomPrompt()}---");
    }

    public void DisplayQuestion()
    {
        Console.WriteLine(GetRandomQuestion());
    }
}