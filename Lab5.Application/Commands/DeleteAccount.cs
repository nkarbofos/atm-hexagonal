namespace NamespaceLab5;

public class DeleteAccount : CommandType
{
    public DeleteAccount(AccountService accountService, OperationService operationService) : base(accountService, operationService)
    {
        CommandStr = "delete";
    }

    public override bool Execute(string[] args)
    {
        if (!AssertArgsValid(args.Length == 1))
            return false;

        int accountID = int.Parse(args[0]);
        if (!AssertAccountExist(accountID))
            return false;

        AccService.DeleteAccountByID(accountID);
        Console.WriteLine("DELETE");

        return true;
    }
}