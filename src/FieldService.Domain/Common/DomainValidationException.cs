namespace FieldService.Domain.Common;

public sealed class DomainValidationException(string field, string message, Exception? innerException = null) : Exception(message, innerException)
{
    public string Field { get; } = field;
}