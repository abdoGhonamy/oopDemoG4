using System.Text;
using System.Text.RegularExpressions;

namespace Bank;

class Program
{
    
    static void Add(int x, int y)
    {
        
    } 
    static void Add(double x, int y)
    {
            
    }

    static void Add()
    {
        
    }
    
     static  void PrintBalanceAfterWith(BankAccount c,decimal amount)
    {
        c.withdraw(amount);
        Console.WriteLine(c.Balance);
    }

    #region MyRegion

    // public class Animal
    // {
    //    public virtual void sound()
    //     {
    //         Console.WriteLine("Animal Sound");
    //     }
    // }
    //
    // public class Dog : Animal
    // {
    //    public  override void sound()
    //     {
    //         Console.WriteLine("Dog Sound");
    //     }
    // }

    #endregion
    static void Main(string[] args)
    {
        // Animal ani = new Animal();
        // ani.sound();
        // Dog jak =  new Dog();
        // jak.sound();
        // Animal Do= new Dog();
        // Do.sound();
        
        
        #region MyRegion

        #region intro
// string[,] Stds = { {"ahmed" ,"10","3loom math"},{"hamda","-20","teaching"} };
        
        
        
        //oop ------> programming paradigm  (Units) ----> data  , behaviar
        // bank == cst /client == bankAccount ===transactions 
        
        
        // bK.withdraw(1000);
        // bK.deposit(200);
        // bK.Balance = 100;
        
        
        // Console.WriteLine(bK.Balance);
        

        #endregion

        #region Navigation
        //
        // BankAccount Bankkacc = new BankAccount();
        // Client c = new Client();
        // c.FirstName = "hamada";
        // Client c1 = new Client();
        // c1.FirstName = "hoda";
        // BankAccount b;
        // b = Bankkacc;
        // BankAccount acc2 = new BankAccount();
        //
        // b.Owner = c;
        // acc2.Owner = c1;
        //
        // Console.WriteLine(b.Owner.FirstName);
        // Console.WriteLine(acc2.Owner.FirstName);

        #endregion

        #region Exception handling

        // int x = 0;
        // int y = 20;
        // Exception e = new Exception("X is eqal zero");
        // if(x==0)
        //     throw e;
        // int z = x / y;
        // int.Parse("23423saf");
        // checked
        // {
        //     
        //     long a = 100000000000000000;
        //     int u = (int)a;
        //     unchecked
        //     {
        //         Console.WriteLine(u);
        //     }
        //     
        // }

        // throw new Exception("heii");
        // try
        // {
        //    
        // }
        // catch(Exception ex)
        // {
        //     Console.WriteLine();
        // }
        //



        // try
        // {
        //     int z = x / 0;
        //     Console.WriteLine("hi mr try");
        // }
        // catch(InvalidCastException)
        // {
        //     Console.WriteLine("hello mr Catch");
        // }
        // finally
        // {
        //     Console.WriteLine("hi mr finally"); 
        // }
        // Console.WriteLine("mr hello");
        //

        #endregion

        #region Without Organising

        // Bank BankMasr = new Bank();
        // BankMasr.BankName = "BankMasr";
        //
        // Client c1 = new Client();  // Bank BankMasr = new Bank();
        // Client c2 = new Client();  // Bank BankMasr = new Bank();
        // c1.FirstName = "hamada";
        // c1.LastName = "Hoda";
        // BankMasr.Clients.Add(c1);
        // BankMasr.Clients.Add(c2);


        // BankAccount bk1 = new BankAccount(1000,"234234121",c1);
        // BankAccount bk2 = new BankAccount();
        // BankAccount bk2 = new BankAccount();
        // bk1.Balance = 1000;
        // bk1.AccountNumber = "234234121";
        // bk1.Owner = c1;
        // bk2.Balance = 1000;
        // bk2.AccountNumber = "334234121";
        // bk1.Owner = c1;

        // Console.WriteLine(bk1.Balance);
        // Console.WriteLine(  bk1.Owner.FullName);


        // c1.BankAccounts.Add(bk1);
        // c1.BankAccounts.Add(bk2);

        // for (int i = 0; i < c1.BankAccounts.Count; i++)
        // {
        //     Console.WriteLine(c1.BankAccounts[i].AccountNumber);
        //     
        // }
        //
        // List<string> s = new List<string>() { "ahmed", "hoda", "hamda" };
        //
        //
        // foreach (string item in s)
        // {
        //     Console.WriteLine(item);
        // }


        #endregion

        //  Bank MyBank = new Bank("Bank naser");
        //  Client cst = new Client("010000015132", "Abdelbadea", "gh", @"abdelbadea@gmail.com", "01067610535");
        //
        // bool IsCreatedSuc =  MyBank.CreateNewAccount(500, cst);
        //
        // if(IsCreatedSuc) Console.WriteLine("Account created successfully");
        // else Console.WriteLine("Account not created");
        //


        // Console.WriteLine((int)1.2);
        // decimal y = 13;
        // decimal re = y;
        // byte digit;
        // string binary = "";
        //
        // while (re > 0)
        // {
        //     digit = (byte)(re % 2);
        //     binary = $"{digit}{binary}";
        //     Console.WriteLine(binary);
        //     re =((int)re )/ 2;
        //     Console.WriteLine(re);
        // }


        // int x1;
        // int  y1;
        //
        // int x2;
        // int y2;
        //
        // int x3;
        // int y3;
//        void Changechar(ref string s, int num,char ch)
//        {
//            StringBuilder sb = new StringBuilder(s);
//            sb[num] = ch;
//            s = sb.ToString();
//        }
//
//        string str = "ahmed";
//        Changechar(ref str ,2,'t');
//
//        Console.WriteLine(str);
//
//        int[] arr = [1,5,4,323,2,2,4523,432,2];
//
//        int[,] twoD = {{1,2},{2,4}};
//        int[,] twoD2 = new int[2, 2]{{0,0},{0,0}} ;
//       
//        Array.Copy(twoD,twoD2,3);
//
//
// for (var i = 0; i < twoD2.GetLength(0); i++)
// {
//     for(int j=0;j<twoD2.GetLength(1);j++)
//                 Console.Write($"{twoD2[i,j]}  ");
//     Console.WriteLine();
// }

        #endregion

        // SavingAccount sAcc = new SavingAccount();
        //
        // sAcc.Balance = 1000;
        // sAcc.Owner = c;
        // Console.WriteLine(sAcc.CreatedAt);

        #region Boxing

        //
        // object i = 2;  //boxing
        //
        // void Add2(object x, object y)
        // {
        //   
        // }
        //
        // Add2(5.5, "a;lsdkjf");

        #endregion

        Client c = new Client("102020","","","abdelbadeaghoanmy@gmial.com","01067610535");
        // CurrentAccount cAcc = new CurrentAccount(1100,"2341234123",c);
        //
        // Console.WriteLine(cAcc.Balance);
        // SavingAccount sv = new SavingAccount(1400,"21341234",c);
        //
        // Console.WriteLine(sv.Balance);

        #region EmailValidation

       //  string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
       //
       //
       // bool isValid =  Regex.IsMatch("abdo@hotmail.io", emailPattern);
       //
       // if(isValid) Console.WriteLine("Valid");
       // else Console.WriteLine("notValid");

        #endregion

        // PrintBalanceAfterWith(cAcc,1200);// 0  logical error 
        //
        // PrintBalanceAfterWith(sv,1200);// 1000



    }
}