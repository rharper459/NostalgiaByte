namespace NostalgiaByte.DAL.Repositories;

public enum PersistenceConflict
{
    ConsoleName,
    ManufacturerName,
    PrimaryLocation
}

public sealed class PersistenceConflictException(PersistenceConflict conflict, Exception innerException)
    : Exception("A database constraint was violated.", innerException)
{
    public PersistenceConflict Conflict { get; } = conflict;
}