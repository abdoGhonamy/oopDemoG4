namespace Bank;

public sealed class CurrentAccount:BankAccount
{
    public decimal OverdraftLimit { get; set; } = 1000m;


    public CurrentAccount(decimal balance,Guid id, Client owner): base(balance,id, owner)
    {
      
    }
   
    public override void withdraw(decimal amount)
    {
        
       if (amount > Balance)
        {
            
            amount -= Balance;
            Balance = 0;
            OverdraftLimit -=amount ;
        }
       else if (amount <= Balance)
       {
           Balance -= amount;
       }
       else
       {
           Console.WriteLine("insufficient Balance");
       }
       
    }
  

  


}