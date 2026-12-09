namespace LibrariesSystem.Api.Models;

public class AppUser
{
    public int AppUserId { get; set; }
    public string UserName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "User";
}
