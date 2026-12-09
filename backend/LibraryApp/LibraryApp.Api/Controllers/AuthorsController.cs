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
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAll() =>
        Ok((await db.Authors.AsNoTracking().ToListAsync()).Select(ToDto));

    [HttpGet("{fullName}")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthorDto>> Get(string fullName)
    {
        var a = await db.Authors.AsNoTracking().FirstOrDefaultAsync(x =>
            (x.FirstName + " " + (x.MiddleName == null ? "" : x.MiddleName + " ") + x.LastName) == fullName);
        return a is null ? NotFound() : Ok(ToDto(a));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<ActionResult<AuthorDto>> Create(AuthorRequest request)
    {
        var a = new Author { FirstName = request.FirstName.Trim(), LastName = request.LastName.Trim(), MiddleName = request.MiddleName?.Trim() };
        if (await db.Authors.AnyAsync(x => x.FirstName == a.FirstName && x.LastName == a.LastName && x.MiddleName == a.MiddleName))
            return Conflict("Такий автор вже існує.");
        db.Authors.Add(a); await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { fullName = FullName(a) }, ToDto(a));
    }

    [HttpPut("{fullName}")]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Update(string fullName, AuthorRequest request)
    {
        var a = await db.Authors.FirstOrDefaultAsync(x =>
            (x.FirstName + " " + (x.MiddleName == null ? "" : x.MiddleName + " ") + x.LastName) == fullName);
        if (a is null) return NotFound();
        a.FirstName = request.FirstName.Trim(); a.LastName = request.LastName.Trim(); a.MiddleName = request.MiddleName?.Trim();
        await db.SaveChangesAsync(); return NoContent();
    }

    [HttpDelete("{fullName}")]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Delete(string fullName)
    {
        var a = await db.Authors.FirstOrDefaultAsync(x =>
            (x.FirstName + " " + (x.MiddleName == null ? "" : x.MiddleName + " ") + x.LastName) == fullName);
        if (a is null) return NotFound();
        if (await db.Literature.AnyAsync(x => x.AuthorId == a.AuthorId)) return Conflict("Спочатку змініть автора пов'язаних книг.");
        db.Authors.Remove(a); await db.SaveChangesAsync(); return NoContent();
    }
}
