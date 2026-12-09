namespace LibrariesSystem.Api.Models;

public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public ICollection<LiteratureGenre> LiteratureGenres { get; set; } = new List<LiteratureGenre>();
}
