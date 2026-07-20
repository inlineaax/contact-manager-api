using ContactManager.Domain.Entities;
using ContactManager.Domain.Repositories;
using ContactManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Infrastructure.Repositories;

public sealed class ContactRepository(ContactDbContext context) : IContactRepository
{
    public async Task AddAsync(Contact contact, CancellationToken cancellationToken)
    {
        await context.Contacts.AddAsync(contact, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Contact>> GetAllActiveAsync(
        CancellationToken cancellationToken)
    {
        return await context.Contacts
            .AsNoTracking()
            .Where(contact => contact.IsActive)
            .OrderBy(contact => contact.Name)
            .ToArrayAsync(cancellationToken);
    }

    public Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return context.Contacts.SingleOrDefaultAsync(contact => contact.Id == id, cancellationToken);
    }

    public void Delete(Contact contact)
    {
        context.Contacts.Remove(contact);
    }
}
