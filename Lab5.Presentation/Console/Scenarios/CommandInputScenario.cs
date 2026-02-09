namespace NamespaceLab5;

public abstract class CommandInputScenario
{
    protected CommandChainLink Chain { get; init; }

    protected CommandInputScenario(CommandChainLink chain)
    {
        Chain = chain;
    }

    public abstract string[] GetArgs(string[] words);

    public bool Run()
    {
        Console.WriteLine("Enter command:");
        string? input = Console.ReadLine();
        if (input == null || input == "exit")
        {
            return false;
        }

        string[] words = ArgParser.Parse(input);
        if (words.Length >= 1)
        {
            string[] args = GetArgs(words);
            Chain.Execute(args[0], args.Skip(1).ToArray());
        }

        return true;
    }
}