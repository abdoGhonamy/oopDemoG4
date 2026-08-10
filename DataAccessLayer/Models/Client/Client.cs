using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Bank;

public class Client
{
    #region fields

    private string _email;
    private string _phoneNumber;
    

    #endregion
    #region properties
    
    public string Id  { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string FullName => $"{FirstName} {LastName}";

    [EmailAddress]
    public string Email
    {
        get
        {
            return _email;
        }
        set
        {
            if (Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                _email = value;
            }
            else
            {
                Console.WriteLine("Invalid email");
            }
        }
    }
    
    public string PhoneNumber
    {
        get
        {
            return _phoneNumber;
        }
        set
        {
            if (Regex.IsMatch(value, @"^01[0-2]\d{1,8}$"))
            {
                _phoneNumber = value;
            }else Console.WriteLine("Invalid phone number");
        }
    }

    public List<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();
    #endregion



    #region Constructors

    public Client(string  id, string firstName, string lastName, string email, string phoneNumber)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName; 
        Email = email;
        PhoneNumber = phoneNumber;

    }

   
    #endregion
    
    #region Methods


    public bool AddAccount(BankAccount account)
    {
        try
        {
            BankAccounts.Add(account);
            return true;
        }
        catch
        {
            return false;
        }
       
        
    }
    

    #endregion
}