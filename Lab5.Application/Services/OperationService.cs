namespace NamespaceLab5;

public class OperationService
{
    private readonly OperationRepository _repository;

    public OperationService(OperationRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<OperationType> GetAccountOperations(int accountID)
    {
        return _repository.GetAccountOperations(accountID);
    }

    public void InsertOperation(OperationType operation)
    {
        _repository.InsertOperation(operation);
    }
}