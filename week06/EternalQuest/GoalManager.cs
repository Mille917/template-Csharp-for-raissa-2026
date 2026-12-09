using System;
using System.Collections.Generic;
using System.IO;

namespace EternalQuest
{
    public class GoalManager
    {
        private List<Goal> _goals = new List<Goal>();
        private int _score = 0;
        public void Start()
        {
            string choice = "";
            while (choice != "6")
            {
                DisplayPlayerInfo();
                Console.WriteLine("Menu Options:");
                Console.WriteLine("1. Create New Goal");
                Console.WriteLine("2. List Goals");
                Console.WriteLine("3. Save Goals");
                Console.WriteLine("4. Load Goals");
                Console.WriteLine("5.Record Event");
                Console.WriteLine("6.Quit");
                Console.Write("Select a choice from the menu: ");
                choice = Console.ReadLine();

                if (choice == "1") CreateGoal();
                else if (choice == "2") ListGoalDetails();
                else if (choice == "3") SaveGoals();
                else if (choice == "4") LoadGoals();
                else if (choice == "5") RecordEvent();
                else if (choice == "6") Console.WriteLine("Keep shining on your Eternal Quest! Goodbye!");
                else Console.WriteLine("Invalid choice.Please select a valide option (1-6).");
            }
        }
        public void DisplayPlayerInfo()
        {
            int level = (_score / 500) + 1;
            string rank = level switch
            {
                1 => "Novice Seeker",
                2 => "Faithful Traveler",
                3 => "Diligent Disciple",
                4 => "Convenant Knight",
                5 => "Eternal Champion",
                _ => "Legendary Hero"
            };
            Console.WriteLine($"\n You have {_score} points. | Level {level}: {rank} \n");
        }
        public void ListGoalNames()
        {
            Console.WriteLine("The goals are:");
            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($" {i + 1}. {_goals[i].GetShortName()}");
            }
        }
        public void ListGoalDetails()
        {
            Console.WriteLine("\nThe goals are: ");
            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($" {i + 1}. {_goals[i].GetDetailsString()}");
            }

        }
        public void CreateGoal()
        {
            Console.WriteLine("\nThe types of goals are:");
            Console.WriteLine("1. Simple Goal");
            Console.WriteLine("2. Eternal Goal");
            Console.WriteLine("3. Checklist Goal");
            Console.Write("Which type of goal would you like to create? ");
            string type = Console.ReadLine();

            Console.Write("What is the name of your goal? ");
            string name = Console.ReadLine();

            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();

            Console.Write("What is the amount of points associated with this goal? ");
            int points = int.Parse(Console.ReadLine());

            if (type == "1")
            {
                _goals.Add(new SimpleGoal(name, description, points));
            }
            else if (type == "2")
            {
                _goals.Add(new EternalGoal(name, description, points));
            }
            else if (type == "3")
            {
                Console.Write("How many times does this goal need to be accomplished for a bonus? ");
                int target = int.Parse(Console.ReadLine());

                Console.Write("What is the bonus for accomplishing it that many times? ");
                int bonus = int.Parse(Console.ReadLine());

                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
            }
            else
            {
                Console.WriteLine("Invalid goal type.");
            }
        }

        public void RecordEvent()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("\nNo goals available to record yet.");
                return;
            }

            ListGoalNames();
            Console.Write("Which goal did you accomplish? ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index >= 0 && index < _goals.Count)
            {
                int oldLevel = (_score / 500) + 1;
                int earned = _goals[index].RecordEvent();
                _score += earned;
                int newLevel = (_score / 500) + 1;

                Console.WriteLine($"Congratulations! You have earned {earned} points!");
                Console.WriteLine($"You now have {_score} points.");

                if (newLevel > oldLevel)
                {
                    Console.WriteLine($"*** LEVEL UP! You have reached level {newLevel}! ***");
                }
            }
            else
            {
                Console.WriteLine("Invalid goal selection.");
            }
        }

        public void SaveGoals()
        {
            Console.Write("What is the filename for the goal file? ");
            string filename = Console.ReadLine();

            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);
                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }
            Console.WriteLine("Goals saved successfully!");
        }

        public void LoadGoals()
        {
            Console.Write("What is the filename for the goal file? ");
            string filename = Console.ReadLine();

            if (!File.Exists(filename))
            {
                Console.WriteLine("File not found!");
                return;
            }

            string[] lines = File.ReadAllLines(filename);
            _goals.Clear();
            _score = int.Parse(lines[0]);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] typeAndData = lines[i].Split(':');
                string goalType = typeAndData[0];
                string[] parts = typeAndData[1].Split('|');

                if (goalType == "SimpleGoal")
                {
                    _goals.Add(new SimpleGoal(parts[0], parts[1], int.Parse(parts[2]), bool.Parse(parts[3])));
                }
                else if (goalType == "EternalGoal")
                {
                    _goals.Add(new EternalGoal(parts[0], parts[1], int.Parse(parts[2])));
                }
                else if (goalType == "ChecklistGoal")
                {
                    _goals.Add(new ChecklistGoal(parts[0], parts[1], int.Parse(parts[2]), int.Parse(parts[4]), int.Parse(parts[3]), int.Parse(parts[5])));
                }
            }

            Console.WriteLine("Goals loaded successfully!");
        }
    }
}