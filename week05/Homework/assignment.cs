//Assignement.cs

public class Assignment
{
    // 1. Secret boxes (private variable) to hold the name and topic
    private string _studentName;
    private string _topic;

    //2. The "Builder" (Constructor) thzt fills the boxes when we make a new assignement
    public Assignment(string studentName, string topic)
    {
        _studentName = studentName;
        _topic = topic;
    }
    
    //3/ A helper button (Method) that glues the name and topic together
    public string GetSummary()
    {
        return $"{_studentName} - {_topic}";
    }

    public string GetStudentName()
    {
        return _studentName;
    }
}