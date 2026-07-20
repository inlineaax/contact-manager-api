using ContactManager.Domain.Entities;
using ContactManager.Domain.Enums;
using ContactManager.Domain.Exceptions;
using FluentAssertions;
using Xunit;

namespace ContactManager.Domain.Tests;

public sealed class ContactTests
{
    private static readonly DateOnly Today = new(2026, 7, 20);
    private static readonly DateTime UtcNow = new(2026, 7, 20, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_WithValidData_ShouldCreateActiveContact()
    {
        var contact = CreateContact(new DateOnly(1990, 5, 15));

        contact.Id.Should().NotBeEmpty();
        contact.Name.Should().Be("John Doe");
        contact.IsActive.Should().BeTrue();
        contact.GetAge(Today).Should().Be(36);
    }

    [Fact]
    public void Constructor_ShouldTrimName()
    {
        var contact = new Contact("  John Doe  ", new DateOnly(1990, 5, 15), Gender.Male, Today, UtcNow);

        contact.Name.Should().Be("John Doe");
    }

    [Theory]
    [InlineData(2008, 7, 20)]
    [InlineData(2008, 1, 1)]
    public void Constructor_WhenContactIsAtLeast18_ShouldCreateContact(int year, int month, int day)
    {
        var action = () => CreateContact(new DateOnly(year, month, day));

        action.Should().NotThrow();
    }

    [Fact]
    public void Constructor_WhenBirthdayHasNotOccurred_ShouldCalculatePreviousAge()
    {
        var contact = CreateContact(new DateOnly(1990, 12, 1));

        contact.GetAge(Today).Should().Be(35);
    }

    [Fact]
    public void Constructor_WhenContactIsUnder18_ShouldThrow()
    {
        var action = () => CreateContact(new DateOnly(2008, 7, 21));

        action.Should()
            .Throw<DomainValidationException>()
            .WithMessage("*at least 18 years old*");
    }

    [Fact]
    public void Constructor_WhenBirthDateIsToday_ShouldRejectZeroAge()
    {
        var action = () => CreateContact(Today);

        action.Should().Throw<DomainValidationException>();
    }

    [Fact]
    public void Constructor_WhenBirthDateIsInFuture_ShouldThrow()
    {
        var action = () => CreateContact(Today.AddDays(1));

        action.Should()
            .Throw<DomainValidationException>()
            .WithMessage("*cannot be in the future*");
    }

    [Fact]
    public void Constructor_WhenNameIsEmpty_ShouldThrow()
    {
        var action = () => new Contact(" ", new DateOnly(1990, 5, 15), Gender.Male, Today, UtcNow);

        action.Should()
            .Throw<DomainValidationException>()
            .WithMessage("*name is required*");
    }

    [Fact]
    public void Deactivate_WhenActive_ShouldMakeContactInactive()
    {
        var contact = CreateContact(new DateOnly(1990, 5, 15));

        contact.Deactivate(UtcNow.AddMinutes(1));

        contact.IsActive.Should().BeFalse();
        contact.UpdatedAt.Should().Be(UtcNow.AddMinutes(1));
    }

    [Fact]
    public void Activate_WhenInactive_ShouldMakeContactActive()
    {
        var contact = CreateContact(new DateOnly(1990, 5, 15));
        contact.Deactivate(UtcNow.AddMinutes(1));

        contact.Activate(UtcNow.AddMinutes(2));

        contact.IsActive.Should().BeTrue();
        contact.UpdatedAt.Should().Be(UtcNow.AddMinutes(2));
    }

    [Fact]
    public void Update_WhenInactive_ShouldThrow()
    {
        var contact = CreateContact(new DateOnly(1990, 5, 15));
        contact.Deactivate(UtcNow.AddMinutes(1));

        var action = () => contact.Update(
            "Jane Doe",
            new DateOnly(1992, 3, 10),
            Gender.Female,
            Today,
            UtcNow.AddMinutes(2));

        action.Should().Throw<DomainValidationException>().WithMessage("*inactive*");
    }

    private static Contact CreateContact(DateOnly birthDate)
    {
        return new Contact("John Doe", birthDate, Gender.Male, Today, UtcNow);
    }
}
