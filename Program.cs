using Npgsql;

namespace NamespaceLab5;

public class Program
{
    public static void Main(string[] mainArgs)
    {
        string connectionString = "Host=127.0.0.1;Port=5432;Database=lab5;Username=labs;Password=labs";
        var dataSource = NpgsqlDataSource.Create(connectionString);

        var accountRepository = new AccountRepository(dataSource);
        var operationRepository = new OperationRepository(dataSource);

        var userService = new UserService(accountRepository);
        var adminService = new AdminService(accountRepository);
        var operationService = new OperationService(operationRepository);

        var adminChainLink = new CommandChainLink();
        adminChainLink.AddNext(new CreateAccount(adminService, operationService));
        adminChainLink.AddNext(new DeleteAccount(adminService, operationService));
        adminChainLink.AddNext(new DisplayBalance(adminService, operationService));
        adminChainLink.AddNext(new DepositMoney(adminService, operationService));
        adminChainLink.AddNext(new WithdrawMoney(adminService, operationService));
        adminChainLink.AddNext(new DisplayHistory(adminService, operationService));

        var userChainLink = new CommandChainLink();
        userChainLink.AddNext(new DisplayBalance(userService, operationService));
        userChainLink.AddNext(new DepositMoney(userService, operationService));
        userChainLink.AddNext(new WithdrawMoney(userService, operationService));
        userChainLink.AddNext(new DisplayHistory(userService, operationService));

        var roleChoiceScenario = new RoleChoiceScenario();
        var adminCommandInputScenario = new AdminCommandInputScenario(adminChainLink);
        var adminIdentificationScenario = new AdminIdentificationScenario(adminService);
        var userCommandInputScenario = new UserCommandInputScenario(userChainLink);
        var userIdentificationScenario = new UserIdentificationScenario(userService);

        bool isAdmin = roleChoiceScenario.Run();
        if (isAdmin)
        {
            if (!adminIdentificationScenario.Run())
                return;
            while (adminCommandInputScenario.Run())
            {
            }
        }
        else
        {
            int accountID = userIdentificationScenario.Run();
            userCommandInputScenario.SetAccountID(accountID);
            while (userCommandInputScenario.Run())
            {
            }
        }
    }
}