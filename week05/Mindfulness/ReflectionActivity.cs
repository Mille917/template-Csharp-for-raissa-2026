// ReflectionActivity.cs

using System;
using System.Collections.Generic;

namespace Mindfulness
{
    public class ReflectionActivity : Activity
    {
        private readonly List<string> _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you learned something new.",
            "Think of a time when you made a mistake and learned from it.",
            "Think of a time when you felt truly proud of yourself.",
            "Think of a time when you experienced something truly amazing."
        };

        private readonly List<string> _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you feel when it happened?",
            "What did you learn from this experience?",
            "How can you apply this experience to your life?",
            "What would you do differently if faced with a similar situation?",
            "How did this experience change you?",
            "What did you learn about yourself through this experience?"
        };

        private readonly Random _random = new Random();

        public ReflectionActivity()
            : base("Reflection Activity", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
        {
        }

        private string GetRandomPrompt()
        {
            int index = _random.Next(_prompts.Count);
            return _prompts[index];
        }

        private string GetRandomQuestion()
        {
            int index = _random.Next(_questions.Count);
            return _questions[index];
        }

        public void Run()
        {
            DisplayStartingMessage();

            Console.WriteLine("Consider the following prompt:");
            Console.WriteLine();
            Console.WriteLine($" --- {GetRandomPrompt()} ---");
            Console.WriteLine();
            Console.WriteLine("When you have something in mind, press Enter to continue.");
            Console.ReadLine();

            Console.WriteLine("Now ponder on each of the following questions related to this experience:");
            Console.WriteLine("You may begin in:");
            ShowCountDown(5);
            Console.Clear();

            DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

            while (DateTime.Now < endTime)
            {
                string question = GetRandomQuestion();
                Console.WriteLine($" > {question} ");
                ShowSpinner(8);
                Console.WriteLine();
            }

            DisplayEndingMessage();
        }
    }
}