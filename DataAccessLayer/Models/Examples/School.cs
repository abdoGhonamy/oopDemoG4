namespace DataAccessLayer.Models.Examples;

public class School
{
    public void startLesson(ITeachable teacher)
    {
        teacher.teach();
    }

    public void StartTest(ITestable teacher)
    {
        teacher.test();
    }
    
}   //open to extend closed to modify