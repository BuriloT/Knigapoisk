namespace Application.Profile.Dto;

public class UserProfileDto
{
    public string Id { get; set; } = default!;
    public string UserName { get; set; } = "";
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Email { get; set; } = "";
    public int CommentsCount { get; set; }
    public int RatingsCount { get; set; }
    public string Role { get; set; } = "User";
}