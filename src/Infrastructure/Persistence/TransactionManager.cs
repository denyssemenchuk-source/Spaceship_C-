using Application.Common.Interfaces;
using LanguageExt;

namespace Infrastructure.Persistence;

public class TransactionManager(ApplicationDbContext context) : ITransactionManager
{
    public async Task<Either<TError, TResult>> ExecuteAsync<TError, TResult>(
        Func<Task<Either<TError, TResult>>> action,
        CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var result = await action();

            if (result.IsRight)
            {
                await transaction.CommitAsync(cancellationToken);
            }
            else
            {
                await transaction.RollbackAsync(cancellationToken);
            }

            return result;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}
