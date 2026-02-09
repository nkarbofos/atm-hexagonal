namespace NamespaceLab5;

public class DisplayBalance : CommandType
{
    public DisplayBalance(AccountService accountService, OperationService operationService) : base(accountService, operationService)
    {
        CommandStr = "balance";
    }

    public override bool Execute(string[] args)
    {
        if (!AssertArgsValid(args.Length == 1))
            return false;

        int accountID = int.Parse(args[0]);
        if (!AssertAccountExist(accountID))
            return false;

        AccountType? account = AccService.FindAccountByID(accountID);
        if (account != null)
            Console.WriteLine(account.Money);
        Console.WriteLine("BALANCE");

        return true;
    }
}