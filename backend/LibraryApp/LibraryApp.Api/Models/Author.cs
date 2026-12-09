namespace LibrariesSystem.Api.Models;

public class Author
{
    public int AuthorId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? MiddleName { get; set; }
    public ICollection<Literature> Literature { get; set; } = new List<Literature>();
}
