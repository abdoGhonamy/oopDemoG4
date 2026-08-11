namespace Bank;

public interface IAccountsBasicOp
{
    void deposit(decimal amount);
    void withdraw(decimal amount);
}