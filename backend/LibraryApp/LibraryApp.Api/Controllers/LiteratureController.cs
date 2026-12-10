using LibrariesSystem.Api.Data;
using LibrariesSystem.Api.DTOs;
using LibrariesSystem.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrariesSystem.Api.Controllers;

[ApiController]
[Route("api/literature")]
public class LiteratureController(LibrariesSystemDbContext db) : ControllerBase
{
    private static LiteratureDto ToDto(Literature x) => new(
        x.Id, x.Title, x.Description, FullName(x.Author),
        x.LiteratureGenres.Select(g => g.Genre.Name).OrderBy(n => n).ToList());

    private static string FullName(Author a) =>
        string.Join(" ", new[] { a.FirstName, a.MiddleName, a.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)));

    private IQueryable<Literature> WithDetails() => db.Literature
        .Include(x => x.Author).Include(x => x.LiteratureGenres).ThenInclude(x => x.Genre);

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<LiteratureDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok((await WithDetails().AsNoTracking().ToListAsync(cancellationToken)).Select(ToDto));

    [HttpGet("{title}")]
    [AllowAnonymous]
    public async Task<ActionResult<LiteratureDto>> GetByTitle(string title, CancellationToken cancellationToken)
    {
        var item = await WithDetails().AsNoTracking().FirstOrDefaultAsync(x => x.Title == title, cancellationToken);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<ActionResult<LiteratureDto>> Create(LiteratureRequest request, CancellationToken cancellationToken)
    {
        var author = await FindAuthor(request.Author, cancellationToken);
        if (author is null) return BadRequest("Автора не знайдено за повним ім'ям.");
        var genres = await FindGenres(request.Genres, cancellationToken);
        if (genres is null) return BadRequest("Один або декілька жанрів не знайдені.");
        if (await db.Literature.AnyAsync(x => x.Title == request.Title.Trim(), cancellationToken))
            return Conflict("Література з такою назвою вже існує.");

        var item = new Literature {
            Title = request.Title.Trim(), Description = request.Description,
            AuthorId = author.AuthorId,
            LiteratureGenres = genres.Select(g => new LiteratureGenre { GenreId = g.Id }).ToList()
        };
        db.Literature.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        var saved = await WithDetails().AsNoTracking().FirstAsync(x => x.Id == item.Id, cancellationToken);
        return CreatedAtAction(nameof(GetByTitle), new { title = saved.Title }, ToDto(saved));
    }

    [HttpPut("{title}")]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Update(string title, LiteratureRequest request, CancellationToken cancellationToken)
    {
        var item = await db.Literature.Include(x => x.LiteratureGenres)
            .FirstOrDefaultAsync(x => x.Title == title, cancellationToken);
        if (item is null) return NotFound();
        var author = await FindAuthor(request.Author, cancellationToken);
        if (author is null) return BadRequest("Автора не знайдено за повним ім'ям.");
        var genres = await FindGenres(request.Genres, cancellationToken);
        if (genres is null) return BadRequest("Один або декілька жанрів не знайдені.");
        var newTitle = request.Title.Trim();
        if (newTitle != title && await db.Literature.AnyAsync(x => x.Title == newTitle, cancellationToken))
            return Conflict("Література з такою назвою вже існує.");

        item.Title = newTitle;
        item.Description = request.Description;
        item.AuthorId = author.AuthorId;
        db.LiteratureGenres.RemoveRange(item.LiteratureGenres);
        item.LiteratureGenres = genres.Select(g => new LiteratureGenre {
            LiteratureId = item.Id, GenreId = g.Id
        }).ToList();
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{title}")]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Delete(string title, CancellationToken cancellationToken)
    {
        var item = await db.Literature.FirstOrDefaultAsync(x => x.Title == title, cancellationToken);
        if (item is null) return NotFound();
        db.Literature.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private Task<Author?> FindAuthor(string fullName, CancellationToken cancellationToken)
    {
        var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2) return Task.FromResult<Author?>(null);
        var first = parts[0];
        var last = parts[^1];
        var middle = parts.Length > 2 ? string.Join(" ", parts.Skip(1).Take(parts.Length - 2)) : null;
        return db.Authors.FirstOrDefaultAsync(
            a => a.FirstName == first && a.LastName == last && a.MiddleName == middle,
            cancellationToken);
    }

    private async Task<List<Genre>?> FindGenres(List<string> names, CancellationToken cancellationToken)
    {
        var normalized = names.Select(x => x.Trim()).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var found = await db.Genres.Where(g => normalized.Contains(g.Name)).ToListAsync(cancellationToken);
        return found.Count == normalized.Count ? found : null;
    }
}
