namespace NamespaceLab5;

public abstract class CommandType
{
    public string CommandStr { get; init; } = "none";

    public CommandType? Successor { get; set; } = null;

    public AccountService AccService { get; init; }

    public OperationService OperService { get; init; }

    protected CommandType(AccountService accountService, OperationService operationService)
    {
        AccService = accountService;
        OperService = operationService;
    }

    public abstract bool Execute(string[] args);

    public bool HandleRequest(string reqCommand, string[] args)
    {
        if (reqCommand == CommandStr)
        {
            return Execute(args);
        }
        else if (Successor != null)
        {
            return Successor.HandleRequest(reqCommand, args);
        }
        else
        {
            Console.WriteLine("Error: command is incorrect");
            return false;
        }
    }

    public bool AssertArgsValid(bool argsValid)
    {
        if (!argsValid)
            Console.WriteLine("Error: args are incorrect");

        return argsValid;
    }

    public bool AssertAccountExist(int accountID)
    {
        if (AccService.FindAccountByID(accountID) == null)
        {
            Console.WriteLine("No such account_id found");
            return false;
        }

        return true;
    }

    public bool AssertAccountNotExist(int accountID)
    {
        if (AccService.FindAccountByID(accountID) != null)
        {
            Console.WriteLine("AccountType with this ID already exists");
            return false;
        }

        return true;
    }
}