namespace NamespaceLab5;

public class WithdrawMoney : CommandType
{
    public WithdrawMoney(AccountService accountService, OperationService operationService) : base(accountService, operationService)
    {
        CommandStr = "out";
    }

    public override bool Execute(string[] args)
    {
        if (!AssertArgsValid(args.Length == 2))
            return false;

        int accountID = int.Parse(args[0]);
        int withdraw = int.Parse(args[1]);
        if (!AssertAccountExist(accountID))
            return false;

        AccountType? account = AccService.FindAccountByID(accountID);
        if (account != null && account.Money < withdraw)
        {
            Console.WriteLine("Not enough money");
            return false;
        }

        AccService.ChangeAccountMoney(accountID, -withdraw);
        OperService.InsertOperation(new OperationType(accountID, -withdraw));
        Console.WriteLine("OUT");

        return true;
    }
}