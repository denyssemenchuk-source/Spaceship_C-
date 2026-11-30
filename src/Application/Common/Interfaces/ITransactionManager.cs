using LanguageExt;

namespace Application.Common.Interfaces;

public interface ITransactionManager
{
    /// <summary>
    /// Runs <paramref name="action"/> inside a database transaction.
    /// Commits on Right, rolls back on Left or when an exception is thrown (the exception is rethrown).
    /// </summary>
    Task<Either<TError, TResult>> ExecuteAsync<TError, TResult>(
        Func<Task<Either<TError, TResult>>> action,
        CancellationToken cancellationToken);
}
