namespace Bank;

public class SavingAccount:BankAccount,IIntersetCalc
{
  public decimal InterestRatePerYear { get; set; } = 0.2m;

  public SavingAccount(decimal balance,Guid id, Client owner):base(balance,id,owner)
  {
      
  }
  
  //method

  public void CalculateBalanceInterstRate()
  {
     decimal years = DateTime.Now.Year - CreatedAt.Year;
     
     base.Balance *= (years*InterestRatePerYear);
    
  }
  
  public override  void withdraw(decimal amount)
  {
      if (Balance >= amount)
      {
          Balance -= amount;
      }
      else Console.WriteLine("Insufficient balance");
  }
  
  
  
}