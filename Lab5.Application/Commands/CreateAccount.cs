namespace NamespaceLab5;

public class CreateAccount : CommandType
{
    public CreateAccount(AccountService accountService, OperationService operationService) : base(accountService, operationService)
    {
        CommandStr = "create";
    }

    public override bool Execute(string[] args)
    {
        if (!AssertArgsValid(args.Length == 2))
            return false;

        int newID = int.Parse(args[0]);
        string newPin = args[1];
        if (!AssertAccountNotExist(newID))
            return false;

        AccService.InsertAccount(new AccountType(newID, newPin, 0, false));
        Console.WriteLine("CREATE");

        return true;
    }
}