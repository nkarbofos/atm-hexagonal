namespace NamespaceLab5;

public class RoleChoiceScenario
{
    public bool Run()
    {
        Console.WriteLine("1: admin \t 2: user");
        string? input = null;
        while (true)
        {
            input = Console.ReadLine();
            if (input == "1") return true;
            else if (input == "2") return false;
        }
    }
}