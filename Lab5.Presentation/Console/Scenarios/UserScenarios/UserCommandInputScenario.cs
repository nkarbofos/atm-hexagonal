namespace NamespaceLab5;

public class UserCommandInputScenario : CommandInputScenario
{
    public int AccountID { get; set; } = -1;

    private bool IsAccountIDSet { get; set; }

    public UserCommandInputScenario(CommandChainLink chain) : base(chain)
    {
        Chain = chain;
        IsAccountIDSet = false;
    }

    public void SetAccountID(int accountID)
    {
        AccountID = accountID;
        IsAccountIDSet = true;
    }

    public override string[] GetArgs(string[] words)
    {
        if (IsAccountIDSet)
        {
            string[] args = new string[words.Length + 1];
            args[0] = words[0];
            args[1] = AccountID.ToString();
            words.Skip(1).ToArray().CopyTo(args, 2);

            return args;
        }
        else
        {
            throw new ArgumentException("Error in code : no AccountID assigned");
        }
    }
}