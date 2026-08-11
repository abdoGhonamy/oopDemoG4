namespace DataAccessLayer.Models.Examples;

public class OnlineTeacher :ITeachable,ITestable
{
   public  void teach()
    {
        Console.WriteLine("Online Teacher is Teaching");
    }

    public void test()
    {
        Console.WriteLine("Online Teacher is Testing");
    }
}