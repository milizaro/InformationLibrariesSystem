using LibrariesSystem.Api.Data;
using LibrariesSystem.Api.DTOs;
using LibrariesSystem.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrariesSystem.Api.Controllers;

[ApiController]
[Route("api/genres")]
public class GenresController(LibrariesSystemDbContext db) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<GenreDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.Genres.AsNoTracking().Select(g => new GenreDto(g.Name)).ToListAsync(cancellationToken));

    [HttpGet("{name}")]
    [AllowAnonymous]
    public async Task<ActionResult<GenreDto>> Get(string name, CancellationToken cancellationToken)
    {
        var g = await db.Genres.AsNoTracking().FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
        return g is null ? NotFound() : Ok(new GenreDto(g.Name));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<ActionResult<GenreDto>> Create(GenreRequest request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        if (await db.Genres.AnyAsync(g => g.Name == name, cancellationToken)) return Conflict("Такий жанр вже існує.");
        var g = new Genre { Name = name };
        db.Genres.Add(g); await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { name = g.Name }, new GenreDto(g.Name));
    }

    [HttpPut("{name}")]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Update(string name, GenreRequest request, CancellationToken cancellationToken)
    {
        var g = await db.Genres.FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
        if (g is null) return NotFound();
        var newName = request.Name.Trim();
        if (await db.Genres.AnyAsync(x => x.Name == newName && x.Id != g.Id, cancellationToken)) return Conflict("Такий жанр вже існує.");
        g.Name = newName; await db.SaveChangesAsync(cancellationToken); return NoContent();
    }

    [HttpDelete("{name}")]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Delete(string name, CancellationToken cancellationToken)
    {
        var g = await db.Genres.FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
        if (g is null) return NotFound();
        if (await db.LiteratureGenres.AnyAsync(x => x.GenreId == g.Id, cancellationToken)) return Conflict("Спочатку приберіть жанр із пов'язаних книг.");
        db.Genres.Remove(g); await db.SaveChangesAsync(cancellationToken); return NoContent();
    }
}
