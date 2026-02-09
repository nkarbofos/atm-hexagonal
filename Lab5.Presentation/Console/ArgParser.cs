namespace NamespaceLab5;

public class ArgParser
{
    public static string[] Parse(string input)
    {
        string[] input_parts = input.Split(' ');
        var words = new List<string>();
        foreach (string w in input_parts)
        {
            if (w.Length > 0)
            {
                words.Add(w);
            }
        }

        string[] args = words.ToArray();
        return args;
    }
}