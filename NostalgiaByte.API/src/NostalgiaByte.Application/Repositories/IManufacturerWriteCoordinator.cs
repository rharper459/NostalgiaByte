namespace NostalgiaByte.Application.Repositories;

public interface IManufacturerWriteCoordinator
{
    Task<TResult> ExecuteAsync<TResult>(
        int manufacturerId,
        Func<Task<TResult>> action,
        CancellationToken cancellationToken);
}
