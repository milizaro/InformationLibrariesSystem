namespace LibrariesSystem.Api.Models;

public class LiteratureGenre
{
    public int LiteratureId { get; set; }
    public Literature Literature { get; set; } = null!;
    public int GenreId { get; set; }
    public Genre Genre { get; set; } = null!;
}
