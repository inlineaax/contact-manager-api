using ContactManager.Domain.Enums;
using ContactManager.Domain.Exceptions;

namespace ContactManager.Domain.Entities;

public sealed class Contact
{
    public const int MinimumAge = 18;
    public const int MaximumNameLength = 150;

    private Contact()
    {
    }

    public Contact(
        string name,
        DateOnly birthDate,
        Gender gender,
        DateOnly today,
        DateTime utcNow)
    {
        Id = Guid.NewGuid();
        SetData(name, birthDate, gender, today);
        IsActive = true;
        CreatedAt = utcNow;
        UpdatedAt = utcNow;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateOnly BirthDate { get; private set; }
    public Gender Gender { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public int GetAge(DateOnly today)
    {
        if (BirthDate > today)
            throw new DomainValidationException("Birth date cannot be in the future.");

        var age = today.Year - BirthDate.Year;

        if (BirthDate > today.AddYears(-age))
            age--;

        return age;
    }

    public void Update(
        string name,
        DateOnly birthDate,
        Gender gender,
        DateOnly today,
        DateTime utcNow)
    {
        EnsureActive();
        SetData(name, birthDate, gender, today);
        UpdatedAt = utcNow;
    }

    public void Activate(DateTime utcNow)
    {
        if (IsActive)
            return;

        IsActive = true;
        UpdatedAt = utcNow;
    }

    public void Deactivate(DateTime utcNow)
    {
        EnsureActive();
        IsActive = false;
        UpdatedAt = utcNow;
    }

    private void SetData(string name, DateOnly birthDate, Gender gender, DateOnly today)
    {
        var normalizedName = name?.Trim();

        if (string.IsNullOrWhiteSpace(normalizedName))
            throw new DomainValidationException("Contact name is required.");

        if (normalizedName.Length > MaximumNameLength)
            throw new DomainValidationException($"Contact name must have at most {MaximumNameLength} characters.");

        if (!Enum.IsDefined(gender))
            throw new DomainValidationException("Gender is invalid.");

        if (birthDate > today)
            throw new DomainValidationException("Birth date cannot be in the future.");

        Name = normalizedName;
        BirthDate = birthDate;
        Gender = gender;

        if (GetAge(today) < MinimumAge)
            throw new DomainValidationException($"Contact must be at least {MinimumAge} years old.");
    }

    private void EnsureActive()
    {
        if (!IsActive)
            throw new DomainValidationException("Contact is inactive.");
    }
}
