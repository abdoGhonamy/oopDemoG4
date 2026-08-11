using System.Text;
using System.Text.RegularExpressions;

namespace Bank;

class Program
{
    
    static void Main(string[] args)
    {


      
     Bank bank = new Bank("BankMasr");
     Client cst = new Client("123453", "ahmed", "mahmoud", "abdo@gmail.com","01067610535");
     bank.CreateNewAccount(10000, cst, "saving");
     bool IsCreated =bank.CreateNewAccount(10000, cst, "current");
     if (IsCreated)
       {
           Console.WriteLine("Account created");
       }else Console.WriteLine("Not Created");
     
     foreach (var cstBankAccount in cst.BankAccounts)
     {
         Console.WriteLine(cstBankAccount.AccountNumber);
     }

     SavingAccount sv = new SavingAccount(34, Guid.NewGuid(), cst);

     void Interset(IIntersetCalc svv)
     {
         svv.CalculateBalanceInterstRate();
     }

     



    }
}