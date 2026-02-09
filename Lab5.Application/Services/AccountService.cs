namespace NamespaceLab5;

public abstract class AccountService
{
    protected AccountRepository Repository { get; init; }

    protected AccountService(AccountRepository repository)
    {
        Repository = repository;
    }

    public AccountType? FindAccountByID(int accountID)
    {
        return Repository.FindAccountByID(accountID);
    }

    public void InsertAccount(AccountType account)
    {
        Repository.InsertAccount(account);
    }

    public void DeleteAccountByID(int accountID)
    {
        Repository.DeleteAccountByID(accountID);
    }

    public void ChangeAccountMoney(int accountID, int moneyChange)
    {
        Repository.ChangeAccountMoney(accountID, moneyChange);
    }
}