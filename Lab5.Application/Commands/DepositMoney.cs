namespace NamespaceLab5;

public class DepositMoney : CommandType
{
    public DepositMoney(AccountService accountService, OperationService operationService) : base(accountService, operationService)
    {
        CommandStr = "in";
    }

    public override bool Execute(string[] args)
    {
        if (!AssertArgsValid(args.Length == 2))
            return false;

        int accountID = int.Parse(args[0]);
        int deposit = int.Parse(args[1]);
        if (!AssertAccountExist(accountID))
            return false;

        AccService.ChangeAccountMoney(accountID, deposit);
        OperService.InsertOperation(new OperationType(accountID, deposit));
        Console.WriteLine("IN");

        return true;
    }
}