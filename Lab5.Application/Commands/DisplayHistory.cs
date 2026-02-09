namespace NamespaceLab5;

public class DisplayHistory : CommandType
{
    public DisplayHistory(AccountService accountService, OperationService operationService) : base(accountService, operationService)
    {
        CommandStr = "history";
    }

    public override bool Execute(string[] args)
    {
        if (!AssertArgsValid(args.Length == 1))
            return false;

        int accountID = int.Parse(args[0]);
        if (!AssertAccountExist(accountID))
            return false;

        foreach (OperationType operation in OperService.GetAccountOperations(accountID))
        {
            Console.WriteLine(operation.MoneyChange);
        }

        Console.WriteLine("HISTORY");

        return true;
    }
}