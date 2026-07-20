using ContactManager.Application.Contacts.DTOs;
using ContactManager.Application.Contacts.Requests;

namespace ContactManager.Application.Abstractions;

public interface IContactService
{
    Task<ContactResponse> CreateAsync(CreateContactRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ContactResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<ContactResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<ContactResponse> UpdateAsync(Guid id, UpdateContactRequest request, CancellationToken cancellationToken);
    Task ActivateAsync(Guid id, CancellationToken cancellationToken);
    Task DeactivateAsync(Guid id, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
