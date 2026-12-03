//WritingAssignment.cs

public class WritingAssignment: Assignment
{
    //Secret box just for the essay title
    private string _title;

    //Take 3 things, passes 2 down to the base assignment
    public WritingAssignment(string studentName, string topic, string title): base(studentName, topic)
    {
        _title = title;
    }

    public string GetWritingInformation()
    {
        // We use GetStudentName() to peek at the name from the base class!
        string studentName = GetStudentName();
        return $"{_title} by {studentName}";
    }
}