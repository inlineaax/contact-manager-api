using System.ComponentModel.DataAnnotations;
using ContactManager.Domain.Enums;

namespace ContactManager.Application.Contacts.Requests;

public sealed record UpdateContactRequest(
    [Required, MaxLength(150)] string Name,
    DateOnly BirthDate,
    Gender Gender);
