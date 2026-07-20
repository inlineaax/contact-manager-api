using ContactManager.Domain.Entities;
using ContactManager.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Infrastructure.Persistence;

public sealed class ContactDbContext(DbContextOptions<ContactDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<Contact> Contacts => Set<Contact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContactDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
