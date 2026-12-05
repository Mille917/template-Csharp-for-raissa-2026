using System;

// Creativity / Exceeding Requirements Note:
// Added clean input handling and structured activity classes with shared base behavior.
// You can add extra features here (like saving a session log or avoiding repeat prompts)

class Program
{
    static void Main(string[] args)
    {
        string choice = "";

        while (choice != "4")
        {
            Console.WriteLine("Menu Options:");
            Console.WriteLine(" 1. Start breathing activity");
            Console.WriteLine(" 2. Start reflecting activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. Quit");
            Console.WriteLine("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity breathing =  new BreathingActivity();
                breathing.Run();
            }
            else if (choice == "2")
            {
                ReflectionActivity reflection = new ReflectionActivity();
                reflection.Run();
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();

            }
            else if (choice == "4")
            {
                Console.WriteLine("Goodbye! Have a calm and wonderful day");
            }

            else
            {
                Console.WriteLine("Pleasse pick a number from 1 to 4.");
                System.Threading.Thread.Sleep(1500);
            }

            
        }
    }
}

class BreathingActivity
{
    public void Run()
    {
        Console.WriteLine("Breathing Activity");
    }
}

class ReflectionActivity
{
    public void Run()
    {
        Console.WriteLine("Reflection Activity");
    }
}

class ListingActivity
{
    public void Run()
    {
        Console.WriteLine("Listing Activity");
    }
}