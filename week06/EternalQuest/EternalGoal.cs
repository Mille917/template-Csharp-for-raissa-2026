namespace EternalQuest
{
    public class EternalGoal: Goal
    {
        public EternalGoal(string name, string description, int points)
              :base(name, description, points)
        {
            
        }
            public override int RecordEvent()
            {
                return GetPoints();
            }

            public override bool IsComplete()
            {
                return false; // Never complete!
            }
            public override string GetStringRepresentation()
            {
                return $"EternalGoal:{GetShortName()}|{GetDescription()}|{GetPoints()}";
            }
        }
    }