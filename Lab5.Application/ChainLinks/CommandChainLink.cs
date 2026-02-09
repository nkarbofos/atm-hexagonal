namespace NamespaceLab5;

public class CommandChainLink
{
    private CommandType? First { get; set; } = null;

    private CommandType? Last { get; set; } = null;

    public void AddNext(CommandType command)
    {
        if (Last == null)
        {
            First = command;
            Last = command;
        }
        else
        {
            Last.Successor = command;
            Last = command;
        }
    }

    public bool Execute(string reqCommand, string[] args)
    {
        if (First == null)
        {
            Console.WriteLine("Error: command is incorrect");
            return false;
        }
        else
        {
            return First.HandleRequest(reqCommand, args);
        }
    }
}