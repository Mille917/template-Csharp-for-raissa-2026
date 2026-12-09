//Goal.cs

using System;

namespace EternalQuest
{
    public abstract class Goal
    {
        private string _shortName;
        private string _description;
        private int _points;

        public Goal(string shortName, string description, int points)
        {
            _shortName = shortName;
            _description = description;
            _points = points;
        }

        public string GetShortName() => _shortName;
        public string GetDescription() => _description;
        public int GetPoints() => _points;

        //Polymorphic method: each child class implements or overrides these!
        public abstract int RecordEvent ();
        public abstract bool IsComplete();
        public abstract string GetStringRepresentation();
        public virtual string GetDetailsString()
        {
            string checkbox = IsComplete() ? "[X]" : "[ ]";
            return $"{checkbox} {GetShortName()} ({GetDescription()})";
        } 
    }
}