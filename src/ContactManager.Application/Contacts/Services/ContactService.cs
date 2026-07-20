using ContactManager.Application.Abstractions;
using ContactManager.Application.Common.Exceptions;
using ContactManager.Application.Contacts.DTOs;
using ContactManager.Application.Contacts.Requests;
using ContactManager.Domain.Common;
using ContactManager.Domain.Entities;
using ContactManager.Domain.Repositories;

namespace ContactManager.Application.Contacts.Services;

public sealed class ContactService(
    IContactRepository contactRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider) : IContactService
{
    public async Task<ContactResponse> CreateAsync(
        CreateContactRequest request,
        CancellationToken cancellationToken)
    {
        var contact = new Contact(
            request.Name,
            request.BirthDate,
            request.Gender,
            dateTimeProvider.Today,
            dateTimeProvider.UtcNow);

        await contactRepository.AddAsync(contact, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(contact);
    }

    public async Task<IReadOnlyCollection<ContactResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var contacts = await contactRepository.GetAllActiveAsync(cancellationToken);
        return contacts.Select(Map).ToArray();
    }

    public async Task<ContactResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var contact = await GetActiveContactAsync(id, cancellationToken);
        return Map(contact);
    }

    public async Task<ContactResponse> UpdateAsync(
        Guid id,
        UpdateContactRequest request,
        CancellationToken cancellationToken)
    {
        var contact = await GetActiveContactAsync(id, cancellationToken);

        contact.Update(
            request.Name,
            request.BirthDate,
            request.Gender,
            dateTimeProvider.Today,
            dateTimeProvider.UtcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(contact);
    }

    public async Task ActivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var contact = await GetContactAsync(id, cancellationToken);
        contact.Activate(dateTimeProvider.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var contact = await GetActiveContactAsync(id, cancellationToken);
        contact.Deactivate(dateTimeProvider.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var contact = await GetContactAsync(id, cancellationToken);
        contactRepository.Delete(contact);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Contact> GetContactAsync(Guid id, CancellationToken cancellationToken)
    {
        return await contactRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new ContactNotFoundException(id);
    }

    private async Task<Contact> GetActiveContactAsync(Guid id, CancellationToken cancellationToken)
    {
        var contact = await GetContactAsync(id, cancellationToken);

        if (!contact.IsActive)
            throw new ContactNotFoundException(id);

        return contact;
    }

    private ContactResponse Map(Contact contact)
    {
        return new ContactResponse(
            contact.Id,
            contact.Name,
            contact.BirthDate,
            contact.Gender,
            contact.GetAge(dateTimeProvider.Today),
            contact.IsActive);
    }
}
