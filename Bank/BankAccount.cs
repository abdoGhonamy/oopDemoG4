namespace Bank;

public class BankAccount
{
    
    //data
    #region fields

    //data fields 
   // "04979483984928"
    private decimal  _balance;
    

    #endregion
    


    #region Properties

//Properties 
    public decimal Balance  //-10
    {
        get
        {
            return _balance;
        }
        set
        {
            if(value >=0)
                _balance = value;
            else Console.WriteLine("invalid input");
        }
    }
//Auto Properties
    public string AccountNumber { get; set; }


    public  Client Owner { set; get; } //navigation Properties 
    
    
    public DateTime CreatedAt { set; get; } =DateTime.Now;



    #endregion
    
    
    //behvaours 

    #region Constructors

    public BankAccount(decimal balance, string accountNumber, Client owner)
    {
        Balance = balance;
        AccountNumber = accountNumber;
        Owner = owner;
    }

    

   
    #endregion

    #region Behavior Methods

    //behaviars mthods 

   


    public void deposit(decimal amount)
    {
        if(amount > 0)
            Balance += amount;
        else Console.WriteLine("Invalid amount");
    }
    
    public virtual void withdraw(decimal amount)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
        }
        else Console.WriteLine("Insufficient balance");
    }
  

    #endregion
    
    
    
} 