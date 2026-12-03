//MathAssignement.cs

//The ": Assignment" snaps this block onto our main Assignment block!
public class MathAssignment : Assignment
{
    // Extra secret boxes just for Math
    private string _textbookSection;
    private string _problems;

    // This builder takes all 4 things!
    // ": base(studentName, topic)" hands the first 2 things down to the main Assignment block
    public MathAssignment(string studentName, string topic, string textbookSection, string problems)
    :base(studentName, topic)
    {
        _textbookSection = textbookSection;
        _problems = problems;
    }

    // A helper button just for Math homework
    public string GetHomeworkList()
    {
        return $"Section {_textbookSection} Problems {_problems}";
    }
}