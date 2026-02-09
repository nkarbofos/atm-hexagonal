namespace NamespaceLab5;

public class AdminIdentificationScenario
{
    private AdminService Service { get; init; }

    public AdminIdentificationScenario(AdminService service)
    {
        Service = service;
    }

    public bool Run()
    {
        Console.WriteLine("Enter password");
        string? passwordInput = Console.ReadLine();
        if (passwordInput != null)
        {
            string password = passwordInput;

            if (!Service.CheckPassword(password))
            {
                Console.WriteLine("Invalid password");
                return false;
            }
        }
        else
        {
            Console.WriteLine("Input is null");
            return false;
        }

        return true;
    }
}