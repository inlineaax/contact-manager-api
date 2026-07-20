using ContactManager.Domain.Entities;

namespace ContactManager.Domain.Repositories;

public interface IContactRepository
{
    Task AddAsync(Contact contact, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Contact>> GetAllActiveAsync(CancellationToken cancellationToken);
    Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    void Delete(Contact contact);
}
