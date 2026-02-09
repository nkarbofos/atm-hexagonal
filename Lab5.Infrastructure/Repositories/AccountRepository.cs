using Npgsql;

namespace NamespaceLab5;

public class AccountRepository
{
    private readonly NpgsqlDataSource? _dataSource = null;

    public AccountRepository()
    {
    }

    public AccountRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public virtual AccountType? FindAccountByID(int accountID)
    {
        string sql = $"SELECT * FROM accounts WHERE account_id = {accountID}";
        if (_dataSource != null)
        {
            NpgsqlCommand command = _dataSource.CreateCommand(sql);
            NpgsqlDataReader reader = command.ExecuteReader();

            if (reader.Read() == false)
            {
                return null;
            }

            var account = new AccountType(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2), reader.GetBoolean(3));
            return account;
        }
        else
        {
            throw new ArgumentException("Error in code: no _dataSource assigned");
        }
    }

    public void InsertAccount(AccountType account)
    {
        if (_dataSource != null)
        {
            NpgsqlCommand command = _dataSource.CreateCommand($"INSERT INTO accounts VALUES ({account.ID}, '{account.Pin}', '{account.Money}', FALSE)");
            command.ExecuteNonQuery();
        }
    }

    public void DeleteAccountByID(int accountID)
    {
        if (_dataSource != null)
        {
            NpgsqlCommand command = _dataSource.CreateCommand($"DELETE FROM accounts WHERE account_id = {accountID}");
            command.ExecuteNonQuery();
        }
    }

    public virtual void ChangeAccountMoney(int accountID, int moneyChange)
    {
        if (_dataSource != null)
        {
            NpgsqlCommand command = _dataSource.CreateCommand($"UPDATE accounts SET money = money + {moneyChange} WHERE account_id = {accountID}");
            command.ExecuteNonQuery();
        }
    }
}