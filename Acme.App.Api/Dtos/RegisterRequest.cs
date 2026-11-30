using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Acme.App.Api.Dtos;

public sealed record RegisterRequest(
    [Required, EmailAddress] string Email,
    [Required, PasswordPropertyText] string Password);