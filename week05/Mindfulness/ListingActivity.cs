using System;
using System.Collections.Generic;

namespace Mindfulness
{
    public class ListingActivity : Activity
    {
        private List<string> _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt peace or joy this month?",
            "Who are some of your peronal heroes?"
        };

        private Random _random = new Random();

        public ListingActivity()
            : base("Listing Activity", "This activity will help you reflect on the good things in your life by having you list as many items as you can in a certain area.")
        {
        }

        private string GetRandomPrompt()
        {
            int index = _random.Next(_prompts.Count);
            return _prompts[index];
        }

        public void Run()
        {
            DisplayStartingMessage();

            Console.WriteLine("List as many responses you can to the following prompt:");
            Console.WriteLine($" --- {GetRandomPrompt()} ---");
            Console.Write("You may begin in: ");
            ShowCountDown(5);
            Console.WriteLine();

            List<string> responses = new List<string>();
            DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

            while (DateTime.Now < endTime)
            {
                Console.Write("> ");
                string item = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(item))
                {
                    responses.Add(item);
                }
            }

            Console.WriteLine($"You listed {responses.Count} items!");
            DisplayEndingMessage();
        }
    }
}