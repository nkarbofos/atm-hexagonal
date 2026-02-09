using Npgsql;

namespace NamespaceLab5;

public class OperationRepository
{
    private readonly NpgsqlDataSource? _dataSource;

    public OperationRepository()
    {
    }

    public OperationRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public IEnumerable<OperationType> GetAccountOperations(int accountID)
    {
        if (_dataSource != null)
        {
            string sql = $"SELECT * FROM operations WHERE account_id = {accountID}";
            NpgsqlCommand command = _dataSource.CreateCommand(sql);
            NpgsqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                yield return new OperationType(reader.GetInt32(1), reader.GetInt32(2));
            }
        }
        else
        {
            throw new ArgumentException("Error in code: no _dataSource assigned");
        }
    }

    public void InsertOperation(OperationType operation)
    {
        if (_dataSource != null)
        {
            NpgsqlCommand command = _dataSource.CreateCommand($"INSERT INTO operations VALUES (DEFAULT, {operation.AccountID}, {operation.MoneyChange})");
            command.ExecuteNonQuery();
        }
    }
}