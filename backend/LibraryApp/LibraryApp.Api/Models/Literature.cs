namespace LibraryApp.Api.Models;

public class Literature
{
    public int LiteratureId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
    public ICollection<LiteratureGenre> LiteratureGenres { get; set; } = new List<LiteratureGenre>();
}
