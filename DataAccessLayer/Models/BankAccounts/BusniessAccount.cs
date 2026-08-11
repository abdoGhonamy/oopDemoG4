namespace Bank;

public class BusniessAccount :BankAccount
{
    public decimal DailyLimit { get; set; } = 1000000m;


    public BusniessAccount(decimal balance,Guid accountNumber, Client owner ):base(balance, accountNumber, owner)
    {
        
    }
    
    public BusniessAccount(decimal balance,Guid accountNumber ):this(balance,accountNumber,null)
    {
        
    }

    public BusniessAccount(decimal balance):this(balance,Guid.NewGuid())
    {
        
    }
    
    public BusniessAccount():this(0)
    {
        
    }
    
    
        
    
  
    public override void withdraw(decimal amount)
    {
        if (amount <= DailyLimit)
        {
            base.withdraw(amount);
        }
    }
}