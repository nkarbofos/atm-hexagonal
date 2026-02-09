namespace NamespaceLab5;

public class UserIdentificationScenario
{
    private UserService Service { get; init; }

    public UserIdentificationScenario(UserService service)
    {
        Service = service;
    }

    public int Run()
    {
        int accountID = -1;
        while (true)
        {
            Console.WriteLine("Enter ID");
            string? accountIDInput = Console.ReadLine();
            if (accountIDInput != null && int.Parse(accountIDInput) != 0)
            {
                accountID = int.Parse(accountIDInput);

                Console.WriteLine("Enter pin");
                string? accountPinInput = Console.ReadLine();
                if (accountPinInput != null)
                {
                    string accountPin = accountPinInput;

                    if (Service.CheckAccountPin(accountID, accountPin))
                    {
                        break;
                    }
                }

                Console.WriteLine("Invalid ID or pin");
            }
        }

        return accountID;
    }
}