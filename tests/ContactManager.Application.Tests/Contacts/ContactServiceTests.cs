using ContactManager.Application.Common.Exceptions;
using ContactManager.Application.Contacts.Requests;
using ContactManager.Application.Contacts.Services;
using ContactManager.Domain.Common;
using ContactManager.Domain.Entities;
using ContactManager.Domain.Enums;
using ContactManager.Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace ContactManager.Application.Tests.Contacts;

public sealed class ContactServiceTests
{
    private readonly Mock<IContactRepository> _repository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _dateTimeProvider = new();
    private readonly DateOnly _today = new(2026, 7, 20);
    private readonly DateTime _utcNow = new(2026, 7, 20, 12, 0, 0, DateTimeKind.Utc);
    private readonly ContactService _service;

    public ContactServiceTests()
    {
        _dateTimeProvider.SetupGet(provider => provider.Today).Returns(_today);
        _dateTimeProvider.SetupGet(provider => provider.UtcNow).Returns(_utcNow);
        _service = new ContactService(_repository.Object, _unitOfWork.Object, _dateTimeProvider.Object);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ShouldPersistAndReturnContact()
    {
        var request = new CreateContactRequest("John Doe", new DateOnly(1990, 5, 15), Gender.Male);

        var response = await _service.CreateAsync(request, CancellationToken.None);

        response.Name.Should().Be("John Doe");
        response.Age.Should().Be(36);
        response.IsActive.Should().BeTrue();
        _repository.Verify(repository => repository.AddAsync(
            It.Is<Contact>(contact => contact.Name == request.Name),
            CancellationToken.None), Times.Once);
        VerifySaveChanges();
    }

    [Fact]
    public async Task GetAllAsync_ShouldMapActiveContacts()
    {
        var contacts = new[] { CreateContact() };
        _repository
            .Setup(repository => repository.GetAllActiveAsync(CancellationToken.None))
            .ReturnsAsync(contacts);

        var response = await _service.GetAllAsync(CancellationToken.None);

        response.Should().ContainSingle();
        response.Single().Name.Should().Be("John Doe");
    }

    [Fact]
    public async Task GetByIdAsync_WhenContactDoesNotExist_ShouldThrow()
    {
        var id = Guid.NewGuid();
        _repository
            .Setup(repository => repository.GetByIdAsync(id, CancellationToken.None))
            .ReturnsAsync((Contact?)null);

        var action = () => _service.GetByIdAsync(id, CancellationToken.None);

        await action.Should().ThrowAsync<ContactNotFoundException>();
    }

    [Fact]
    public async Task GetByIdAsync_WhenContactIsInactive_ShouldThrow()
    {
        var contact = CreateContact();
        contact.Deactivate(_utcNow.AddMinutes(1));
        SetupContact(contact);

        var action = () => _service.GetByIdAsync(contact.Id, CancellationToken.None);

        await action.Should().ThrowAsync<ContactNotFoundException>();
    }

    [Fact]
    public async Task UpdateAsync_WhenContactIsActive_ShouldUpdateAndPersist()
    {
        var contact = CreateContact();
        SetupContact(contact);
        var request = new UpdateContactRequest("Jane Doe", new DateOnly(1992, 3, 10), Gender.Female);

        var response = await _service.UpdateAsync(contact.Id, request, CancellationToken.None);

        response.Name.Should().Be("Jane Doe");
        response.Gender.Should().Be(Gender.Female);
        VerifySaveChanges();
    }

    [Fact]
    public async Task DeactivateAsync_WhenContactIsActive_ShouldDeactivateAndPersist()
    {
        var contact = CreateContact();
        SetupContact(contact);

        await _service.DeactivateAsync(contact.Id, CancellationToken.None);

        contact.IsActive.Should().BeFalse();
        VerifySaveChanges();
    }

    [Fact]
    public async Task ActivateAsync_WhenContactIsInactive_ShouldActivateAndPersist()
    {
        var contact = CreateContact();
        contact.Deactivate(_utcNow.AddMinutes(1));
        SetupContact(contact);

        await _service.ActivateAsync(contact.Id, CancellationToken.None);

        contact.IsActive.Should().BeTrue();
        VerifySaveChanges();
    }

    [Fact]
    public async Task DeleteAsync_WhenContactExists_ShouldDeleteAndPersist()
    {
        var contact = CreateContact();
        SetupContact(contact);

        await _service.DeleteAsync(contact.Id, CancellationToken.None);

        _repository.Verify(repository => repository.Delete(contact), Times.Once);
        VerifySaveChanges();
    }

    private Contact CreateContact()
    {
        return new Contact("John Doe", new DateOnly(1990, 5, 15), Gender.Male, _today, _utcNow);
    }

    private void SetupContact(Contact contact)
    {
        _repository
            .Setup(repository => repository.GetByIdAsync(contact.Id, CancellationToken.None))
            .ReturnsAsync(contact);
    }

    private void VerifySaveChanges()
    {
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(CancellationToken.None), Times.Once);
    }
}
