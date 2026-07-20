using ContactManager.Domain.Enums;

namespace ContactManager.Application.Contacts.DTOs;

public sealed record ContactResponse(
    Guid Id,
    string Name,
    DateOnly BirthDate,
    Gender Gender,
    int Age,
    bool IsActive);
