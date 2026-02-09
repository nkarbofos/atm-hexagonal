namespace NamespaceLab5;

public class AdminService : AccountService
{
    public AdminService(AccountRepository repository) : base(repository)
    {
        Repository = repository;
    }

    public bool CheckPassword(string password)
    {
        AccountType? account = FindAccountByID(0);
        return account != null && password == account.Pin;
    }
}