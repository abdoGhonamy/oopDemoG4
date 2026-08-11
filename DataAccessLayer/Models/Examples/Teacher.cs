namespace DataAccessLayer.Models.Examples;

public class Teacher : ITeachable,ITestable
{
   public void teach()
   {
      Console.WriteLine("Teacher is teaching");
   }

   public void test()
   {
      Console.WriteLine("Teacher is testing");
   }
}