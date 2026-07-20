namespace ContactManager.Application.Common.Exceptions;

public sealed class ContactNotFoundException : Exception
{
    public ContactNotFoundException(Guid id)
        : base($"Contact '{id}' was not found.")
    {
    }
}
