using LibrariesSystem.Api.Data;
using LibrariesSystem.Api.DTOs;
using LibrariesSystem.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrariesSystem.Api.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController(LibrariesSystemDbContext db) : ControllerBase
{
    private static string FullName(Author a) => string.Join(" ", new[] { a.FirstName, a.MiddleName, a.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
    private static AuthorDto ToDto(Author a) => new(a.FirstName, a.LastName, a.MiddleName);

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok((await db.Authors.AsNoTracking().ToListAsync(cancellationToken)).Select(ToDto));

    [HttpGet("{fullName}")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthorDto>> Get(string fullName, CancellationToken cancellationToken)
    {
        var a = await db.Authors.AsNoTracking().FirstOrDefaultAsync(x =>
            (x.FirstName + " " + (x.MiddleName == null ? "" : x.MiddleName + " ") + x.LastName) == fullName,
            cancellationToken);
        return a is null ? NotFound() : Ok(ToDto(a));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<ActionResult<AuthorDto>> Create(AuthorRequest request, CancellationToken cancellationToken)
    {
        var a = new Author { FirstName = request.FirstName.Trim(), LastName = request.LastName.Trim(), MiddleName = request.MiddleName?.Trim() };
        if (await db.Authors.AnyAsync(
            x => x.FirstName == a.FirstName && x.LastName == a.LastName && x.MiddleName == a.MiddleName,
            cancellationToken))
            return Conflict("Такий автор вже існує.");
        db.Authors.Add(a); await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { fullName = FullName(a) }, ToDto(a));
    }

    [HttpPut("{fullName}")]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Update(string fullName, AuthorRequest request, CancellationToken cancellationToken)
    {
        var a = await db.Authors.FirstOrDefaultAsync(x =>
            (x.FirstName + " " + (x.MiddleName == null ? "" : x.MiddleName + " ") + x.LastName) == fullName,
            cancellationToken);
        if (a is null) return NotFound();
        var firstName = request.FirstName.Trim();
        var lastName = request.LastName.Trim();
        var middleName = string.IsNullOrWhiteSpace(request.MiddleName) ? null : request.MiddleName.Trim();
        if (await db.Authors.AnyAsync(x =>
            x.AuthorId != a.AuthorId &&
            x.FirstName == firstName &&
            x.LastName == lastName &&
            x.MiddleName == middleName,
            cancellationToken))
            return Conflict("Такий автор вже існує.");

        a.FirstName = firstName;
        a.LastName = lastName;
        a.MiddleName = middleName;
        await db.SaveChangesAsync(cancellationToken); return NoContent();
    }

    [HttpDelete("{fullName}")]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Delete(string fullName, CancellationToken cancellationToken)
    {
        var a = await db.Authors.FirstOrDefaultAsync(x =>
            (x.FirstName + " " + (x.MiddleName == null ? "" : x.MiddleName + " ") + x.LastName) == fullName,
            cancellationToken);
        if (a is null) return NotFound();
        if (await db.Literature.AnyAsync(x => x.AuthorId == a.AuthorId, cancellationToken)) return Conflict("Спочатку змініть автора пов'язаних книг.");
        db.Authors.Remove(a); await db.SaveChangesAsync(cancellationToken); return NoContent();
    }
}
