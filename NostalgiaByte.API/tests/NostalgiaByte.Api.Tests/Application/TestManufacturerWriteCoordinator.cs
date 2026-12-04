using NostalgiaByte.Application.Repositories;

namespace NostalgiaByte.Api.Tests;

internal sealed class TestManufacturerWriteCoordinator : IManufacturerWriteCoordinator
{
    public Task<TResult> ExecuteAsync<TResult>(
        int manufacturerId,
        Func<Task<TResult>> action,
        CancellationToken cancellationToken)
    {
        return action();
    }
}
