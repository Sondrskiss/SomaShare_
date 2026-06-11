using System;

public interface ITransactionService
{
    Task CompleteTransactionAsync(int transactionId);
}
