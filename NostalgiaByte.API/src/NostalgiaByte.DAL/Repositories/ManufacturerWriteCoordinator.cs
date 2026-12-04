using Microsoft.EntityFrameworkCore;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAL.Data;

namespace NostalgiaByte.DAL.Repositories;

internal sealed class ManufacturerWriteCoordinator(ApplicationDbContext dbContext) : IManufacturerWriteCoordinator
{
    public async Task<TResult> ExecuteAsync<TResult>(
        int manufacturerId,
        Func<Task<TResult>> action,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        await dbContext.Database.ExecuteSqlInterpolatedAsync($"""
            SELECT [Id]
            FROM [dbo].[Manufacturers] WITH (UPDLOCK, ROWLOCK)
            WHERE [Id] = {manufacturerId} AND [DeletedAtUtc] IS NULL
            """, cancellationToken);

        var result = await action();
        await transaction.CommitAsync(cancellationToken);
        return result;
    }
}
