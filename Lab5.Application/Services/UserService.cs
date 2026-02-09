namespace NamespaceLab5;

public class UserService : AccountService
{
    public UserService(AccountRepository repository) : base(repository)
    {
    }

    public bool CheckAccountPin(int accountID, string pin)
    {
        AccountType? account = FindAccountByID(accountID);
        return account != null && pin == account.Pin;
    }
}