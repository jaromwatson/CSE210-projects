public class WritingAssignment : Assignment
{
    private string _title ="";

    public WritingAssignment(string studentname, string topic, string title) : base(studentname, topic)
    {
        _title = title;
    }


    public string GetWrittingInformation()
    {
        return $"{_title} by {_studentName}";
    }



}