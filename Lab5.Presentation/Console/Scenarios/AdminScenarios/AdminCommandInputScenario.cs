namespace NamespaceLab5;

public class AdminCommandInputScenario : CommandInputScenario
{
    public AdminCommandInputScenario(CommandChainLink chain) : base(chain)
    {
        Chain = chain;
    }

    public override string[] GetArgs(string[] words)
    {
        return words;
    }
}