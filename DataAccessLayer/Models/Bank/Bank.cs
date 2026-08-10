namespace Bank;

public class Bank
{

    #region fields
    //data  
    // private string name;
    
#endregion
    
    #region properties

    public string BankName { set; get; }

    public List<BankAccount> Accounts { set; get; } = new List<BankAccount>();

    public List<Client> Clients { set; get; } = new List<Client>();

    #endregion

    public Bank(string bankName)
    {
        BankName = bankName;
    }
    #region Methods

    public bool CreateNewAccount(decimal intialDeposit,Client cst,string accountType)
    {

        if (intialDeposit < 1000) return false;
        if (accountType == "Saving".ToLower())
        {
            string id =  Guid.NewGuid().ToString();
            SavingAccount svAcc = new SavingAccount(intialDeposit,id ,cst);
            cst.BankAccounts.Add(svAcc);
        }else if (accountType == "Current".ToLower())
        {
            string id =  Guid.NewGuid().ToString();
            CurrentAccount cuAcc = new CurrentAccount(intialDeposit,id ,cst);
            cst.BankAccounts.Add(cuAcc);
        }
        else
        {
            return false;
        }

        return true;
    }
    
    
    
    
    
    
    
    
    
    #endregion

}