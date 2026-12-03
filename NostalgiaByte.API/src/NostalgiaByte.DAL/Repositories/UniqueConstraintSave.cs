using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NostalgiaByte.Application.Exceptions;
using NostalgiaByte.DAL.Data;

namespace NostalgiaByte.DAL.Repositories;

internal static class UniqueConstraintSave
{
    public static async Task SaveAsync(
        ApplicationDbContext context,
        string indexName,
        string code,
        string field,
        string message,
        CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException sqlException &&
            (sqlException.Number == 2601 || sqlException.Number == 2627) &&
            sqlException.Message.Contains(indexName, StringComparison.Ordinal))
        {
            throw new ResourceConflictException(code, field, message);
        }
    }
}