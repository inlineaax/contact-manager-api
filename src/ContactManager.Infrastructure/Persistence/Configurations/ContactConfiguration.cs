using ContactManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContactManager.Infrastructure.Persistence.Configurations;

public sealed class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("Contacts");
        builder.HasKey(contact => contact.Id);

        builder.Property(contact => contact.Name)
            .HasMaxLength(Contact.MaximumNameLength)
            .IsRequired();

        builder.Property(contact => contact.BirthDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(contact => contact.Gender)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(contact => contact.IsActive).IsRequired();
        builder.Property(contact => contact.CreatedAt).HasPrecision(0).IsRequired();
        builder.Property(contact => contact.UpdatedAt).HasPrecision(0).IsRequired();

        builder.HasIndex(contact => contact.IsActive)
            .HasDatabaseName("IX_Contacts_IsActive");
    }
}
