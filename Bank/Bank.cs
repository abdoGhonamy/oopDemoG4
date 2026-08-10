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

    // public bool CreateNewAccount(decimal intialDeposit,Client cst)
    // {
    //         // BankAccount bk = new BankAccount();
    //     
    //         if(intialDeposit>1000)bk.Balance =  intialDeposit;
    //         else
    //         {
    //             return false;
    //         }
    //     
    //        Guid gid= new Guid();
    //        bk.AccountNumber=gid.ToString();
    //        bk.Owner=cst;
    //        cst.BankAccounts.Add(bk);
    //        Accounts.Add(bk);
    //        Clients.Add(cst);
    //        return true;
    // }
    
    
    
    
    
    
    
    
    
    #endregion

}