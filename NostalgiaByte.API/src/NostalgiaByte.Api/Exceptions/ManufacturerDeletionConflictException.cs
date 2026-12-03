namespace NostalgiaByte.Api.Exceptions;

internal sealed class ManufacturerDeletionConflictException(int manufacturerId, int activeConsoleCount)
    : Exception($"Manufacturer '{manufacturerId}' cannot be deleted while it has {activeConsoleCount} active console(s). Delete or reassign the consoles first.");