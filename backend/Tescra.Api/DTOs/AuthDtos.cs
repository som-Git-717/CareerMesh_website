using System.ComponentModel.DataAnnotations;
using Tescra.Api.Models;

namespace Tescra.Api.DTOs;

public record RegisterDto(
    [property: Required, EmailAddress] string Email,
    [property: Required, MinLength(6)] string Password,
    [property: Required] string Name,
    [property: Required] UserRole Role
);

public record LoginDto(
    [property: Required, EmailAddress] string Email,
    [property: Required] string Password
);

public record RefreshDto([property: Required] string RefreshToken);

public record AuthResponse(string AccessToken, string RefreshToken);

