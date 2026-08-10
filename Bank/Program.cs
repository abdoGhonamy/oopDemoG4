using System.Text;
using System.Text.RegularExpressions;

namespace Bank;

class Program
{
    
    static void Main(string[] args)
    {
        
        
        
        
        
     Bank bank = new Bank("BankMasr");
     Client cst = new Client("123453", "ahmed", "mahmoud", "abdo@gmail.com","01067610535");
     bool IsCreated =  bank.CreateNewAccount(100, cst, "saving");
     if (IsCreated)
       {
           Console.WriteLine("Account created");
       }else Console.WriteLine("Not Created");
    }
}