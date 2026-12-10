using System.ComponentModel.DataAnnotations;

namespace LibrariesSystem.Api.DTOs;

public record AuthorDto(string FirstName, string LastName, string? MiddleName);
public record AuthorRequest([Required, StringLength(100)] string FirstName,
    [Required, StringLength(100)] string LastName, [StringLength(100)] string? MiddleName);
public record GenreDto(string Name);
public record GenreRequest([Required, StringLength(100)] string Name);

// API uses author/genre names; database IDs remain internal.
public record LiteratureDto(int Id, string Title, string? Description, string Author, IReadOnlyList<string> Genres);
public record LiteratureRequest([Required, StringLength(250)] string Title,
    string? Description, [Required] string Author, [Required] List<string> Genres);
public record RegisterRequest([Required, StringLength(100)] string UserName,
    [Required, MinLength(8)] string Password);
public record LoginRequest([Required] string UserName, [Required] string Password);
public record AuthResponse(string AccessToken, DateTimeOffset ExpiresAtUtc, string TokenType = "Bearer");
